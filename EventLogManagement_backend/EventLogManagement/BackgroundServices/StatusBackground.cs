using EventLogManagement.Services;
using EventLogManagement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace EventLogManagement.BackgroundServices
{
    public class StatusBackground : BackgroundService
    {
        private static readonly TimeSpan CheckInterval = TimeSpan.FromSeconds(30);

        private readonly ILogger<StatusBackground> _logger;
        private readonly IServiceScopeFactory _scopeFactory;


        public StatusBackground(ILogger<StatusBackground> logger, IServiceScopeFactory scopeFactor)
        {
            _logger = logger;
            _scopeFactory = scopeFactor;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken )
        {

            while (!stoppingToken.IsCancellationRequested)

            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var context = scope.ServiceProvider.GetRequiredService<NeondbContext>();
                    var statusService = scope.ServiceProvider.GetRequiredService<EventLogStatusService>();

                    var events = await context.EventLogs.Where(e => e.Statusid == 1 || e.Statusid == 2 || e.Statusid ==4).ToListAsync(stoppingToken);
                    foreach(var eventlog in events)
                    {
                        try
                        {
                            var targetStatus = statusService.GetTargetStatus(eventlog, eventlog.Statusid);

                            if (targetStatus != eventlog.Statusid)
                            {
                                eventlog.Statusid = targetStatus;
                                context.EventLogs.Update(eventlog);
                                await context.SaveChangesAsync(stoppingToken);

                                if (targetStatus == 4)
                                    _logger.LogWarning($"EventLog ID {eventlog.EventLogid} hiányos adatok miatt 4-es státuszba (Pre-Archive) került.");
                                else
                                    _logger.LogInformation($"Updated status for EventLog ID {eventlog.EventLogid} to {targetStatus}");
                            }
                        }
                        catch (Exception ex) when (ex is not OperationCanceledException)
                        {
                            context.Entry(eventlog).State = EntityState.Detached;
                            _logger.LogError(ex, "EventLog ID {EventLogId} státuszának frissítése sikertelen.", eventlog.EventLogid);
                        }
                    }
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
