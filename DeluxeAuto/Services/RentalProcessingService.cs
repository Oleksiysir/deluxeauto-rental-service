namespace DeluxeAuto.Services
{
    public class RentalProcessingService : BackgroundService
    {
        private static readonly TimeSpan Interval = TimeSpan.FromSeconds(2);

        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<RentalProcessingService> _logger;

        public RentalProcessingService(IServiceScopeFactory scopeFactory, ILogger<RentalProcessingService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    scope.ServiceProvider.GetRequiredService<IRentalProcessor>().AdvancePending();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Automatic rental processing failed");
                }

                try
                {
                    await Task.Delay(Interval, stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }
    }
}
