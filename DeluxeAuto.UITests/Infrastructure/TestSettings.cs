namespace DeluxeAuto.UITests.Infrastructure
{
    public static class TestSettings
    {
        private const string BaseUrlVariable = "DELUXEAUTO_BASE_URL";
        private const string HeadlessVariable = "DELUXEAUTO_HEADLESS";

        public const int WindowWidth = 1400;
        public const int WindowHeight = 1000;

        public static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(15);
        public static readonly TimeSpan PageLoadTimeout = TimeSpan.FromSeconds(60);
        public static readonly TimeSpan ProcessingTimeout = TimeSpan.FromSeconds(60);
        public static readonly TimeSpan ServerStartTimeout = TimeSpan.FromSeconds(120);
        public static readonly TimeSpan PollingInterval = TimeSpan.FromSeconds(1);

        private static readonly string? ExternalBaseUrl = Environment.GetEnvironmentVariable(BaseUrlVariable);

        public static bool UsesExternalServer => !string.IsNullOrWhiteSpace(ExternalBaseUrl);

        public static Uri BaseUri { get; internal set; } =
            new(string.IsNullOrWhiteSpace(ExternalBaseUrl) ? "http://127.0.0.1" : ExternalBaseUrl);

        public static bool Headless => ReadFlag(HeadlessVariable, false);

        private static bool ReadFlag(string variable, bool defaultValue) =>
            bool.TryParse(Environment.GetEnvironmentVariable(variable), out bool value) ? value : defaultValue;
    }
}
