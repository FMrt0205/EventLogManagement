using EventLogManagement.Services;

namespace EventLogManagement.BackgroundServices
{
    public class StatusBackground : BackgroundService
    {
        private static readonly TimeSpan CheckInterval = TimeSpan.FromSeconds(30);

        private readonly ILogger<StatusBackground> _logger;
        private readonly IServiceScopeFactory _scopeFactory;

        public StatusBackground(ILogger<StatusBackground> logger, IServiceScopeFactory scopeFactory)
        {
            _logger = logger;
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var updater = scope.ServiceProvider.GetRequiredService<IEventLogStatusUpdater>();
                    await updater.RefreshStatusesAsync(stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Hiba a státuszok frissítése közben, a következő körben újrapróbáljuk.");
                }

                try
                {
                    await Task.Delay(CheckInterval, stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }
    }
}
