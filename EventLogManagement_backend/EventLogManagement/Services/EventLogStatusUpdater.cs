using EventLogManagement.Enum;
using EventLogManagement.Repositories;

namespace EventLogManagement.Services
{
    public class EventLogStatusUpdater : IEventLogStatusUpdater
    {
        private readonly IEventLogRepository _repository;
        private readonly IEventLogStatusService _statusService;
        private readonly ILogger<EventLogStatusUpdater> _logger;

        public EventLogStatusUpdater(IEventLogRepository repository,
                                     IEventLogStatusService statusService,
                                     ILogger<EventLogStatusUpdater> logger)
        {
            _repository = repository;
            _statusService = statusService;
            _logger = logger;
        }

        public async Task RefreshStatusesAsync(CancellationToken cancellationToken)
        {
            var logs = await _repository.GetOpenAsync(cancellationToken);

            foreach (var log in logs)
            {
                try
                {
                    var targetStatus = _statusService.GetTargetStatus(log, log.Statusid);

                    if (targetStatus == (EventStatus?)log.Statusid)
                        continue;

                    log.Statusid = (int)targetStatus;
                    await _repository.SaveChangesAsync(cancellationToken);

                    if (targetStatus == EventStatus.PendingArchive)
                        _logger.LogWarning("EventLog ID {EventLogId} hiányos adatok miatt lezárásra váró státuszba került.", log.EventLogid);
                    else
                        _logger.LogInformation("EventLog ID {EventLogId} új státusza: {Status}", log.EventLogid, targetStatus);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    _repository.DiscardChanges(log);
                    _logger.LogError(ex, "EventLog ID {EventLogId} státuszának frissítése sikertelen.", log.EventLogid);
                }
            }
        }
    }
}
