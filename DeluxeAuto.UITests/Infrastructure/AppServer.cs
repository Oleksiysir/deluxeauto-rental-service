using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace DeluxeAuto.UITests.Infrastructure
{
    public sealed class AppServer : IDisposable
    {
        private const string SolutionFileName = "DeluxeAuto.sln";
        private const string ProjectRelativePath = "DeluxeAuto/DeluxeAuto.csproj";
        private const string BinFolderName = "bin";
        private const string DefaultConfiguration = "Debug";
        private const string EnvironmentVariable = "ASPNETCORE_ENVIRONMENT";
        private const string UrlsVariable = "ASPNETCORE_URLS";
        private const string ConnectionStringVariable = "ConnectionStrings__DeluxeAutoDbContextConnection";
        private const string DevelopmentEnvironment = "Development";
        private const string DataDirectoryPrefix = "deluxeauto-ui-";
        private const string DatabaseFileName = "ui-tests.db";
        private const int OutputTailLength = 20;

        private static readonly TimeSpan CleanupTimeout = TimeSpan.FromSeconds(10);

        private readonly ConcurrentQueue<string> _outputTail = new();
        private Process? _process;
        private DirectoryInfo? _dataDirectory;

        public AppServer()
        {
            if (TestSettings.UsesExternalServer)
            {
                return;
            }

            TestSettings.BaseUri = new Uri($"http://127.0.0.1:{FindFreePort()}");
            _dataDirectory = Directory.CreateTempSubdirectory(DataDirectoryPrefix);
            try
            {
                string databasePath = Path.Combine(_dataDirectory.FullName, DatabaseFileName);
                Start(databasePath);
                WaitUntilResponding();

                if (!File.Exists(databasePath))
                {
                    throw new InvalidOperationException(
                        $"The application ignored {ConnectionStringVariable}; UI tests must not run against its database.");
                }
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        public void Dispose()
        {
            if (_process is { HasExited: false })
            {
                try
                {
                    _process.Kill(entireProcessTree: true);
                    _process.WaitForExit();
                }
                catch (InvalidOperationException)
                {
                }
            }
            _process?.Dispose();
            _process = null;

            if (_dataDirectory is not null)
            {
                DeleteWhenReleased(_dataDirectory);
                _dataDirectory = null;
            }
        }

        private static void DeleteWhenReleased(DirectoryInfo directory)
        {
            var wait = new DefaultWait<DirectoryInfo>(directory)
            {
                Timeout = CleanupTimeout,
                PollingInterval = TestSettings.PollingInterval
            };
            wait.IgnoreExceptionTypes(typeof(IOException), typeof(UnauthorizedAccessException));
            try
            {
                wait.Until(dir =>
                {
                    dir.Refresh();
                    if (dir.Exists)
                    {
                        dir.Delete(recursive: true);
                    }
                    return true;
                });
            }
            catch (WebDriverTimeoutException)
            {
            }
        }

        private static int FindFreePort()
        {
            using var listener = new TcpListener(IPAddress.Loopback, 0);
            listener.Start();
            return ((IPEndPoint)listener.LocalEndpoint).Port;
        }

        private void Start(string databasePath)
        {
            string projectPath = FindProjectPath();
            var startInfo = new ProcessStartInfo("dotnet",
                $"run --no-build --no-launch-profile -c {DetectConfiguration()} --project \"{projectPath}\"")
            {
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                WorkingDirectory = Path.GetDirectoryName(projectPath)!
            };
            startInfo.Environment[EnvironmentVariable] = DevelopmentEnvironment;
            startInfo.Environment[UrlsVariable] = TestSettings.BaseUri.GetLeftPart(UriPartial.Authority);
            startInfo.Environment[ConnectionStringVariable] = $"Data Source={databasePath}";

            _process = Process.Start(startInfo)
                ?? throw new InvalidOperationException("The DeluxeAuto process could not be started.");
            _process.OutputDataReceived += (_, e) => Remember(e.Data);
            _process.ErrorDataReceived += (_, e) => Remember(e.Data);
            _process.BeginOutputReadLine();
            _process.BeginErrorReadLine();
        }

        private void Remember(string? line)
        {
            if (line is null)
            {
                return;
            }
            _outputTail.Enqueue(line);
            while (_outputTail.Count > OutputTailLength)
            {
                _outputTail.TryDequeue(out _);
            }
        }

        private void WaitUntilResponding()
        {
            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
            var wait = new DefaultWait<HttpClient>(client)
            {
                Timeout = TestSettings.ServerStartTimeout,
                PollingInterval = TestSettings.PollingInterval,
                Message = $"DeluxeAuto did not start at {TestSettings.BaseUri}."
            };
            wait.Until(http =>
            {
                if (_process is { HasExited: true })
                {
                    throw new InvalidOperationException(
                        "The DeluxeAuto process exited before it started listening:" + Environment.NewLine +
                        string.Join(Environment.NewLine, _outputTail));
                }

                try
                {
                    using var response = http.GetAsync(TestSettings.BaseUri).GetAwaiter().GetResult();
                    return true;
                }
                catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
                {
                    return false;
                }
            });
        }

        private static string FindProjectPath()
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory is not null && !File.Exists(Path.Combine(directory.FullName, SolutionFileName)))
            {
                directory = directory.Parent;
            }

            return directory is null
                ? throw new DirectoryNotFoundException($"{SolutionFileName} was not found above {AppContext.BaseDirectory}.")
                : Path.Combine(directory.FullName, ProjectRelativePath);
        }

        private static string DetectConfiguration()
        {
            var segments = AppContext.BaseDirectory.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            int binIndex = Array.LastIndexOf(segments, BinFolderName);
            return binIndex >= 0 && binIndex + 1 < segments.Length ? segments[binIndex + 1] : DefaultConfiguration;
        }
    }
}