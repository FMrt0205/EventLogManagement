using EventLogManagement.Enum;
using EventLogManagement.Models;
namespace EventLogManagement.Services
{
    public class EventLogStatusService : IEventLogStatusService, IEventLogPermissions
    {
        private readonly IEventLogValidatorService _validator;
        private readonly TimeProvider _time;

        public EventLogStatusService(IEventLogValidatorService validator, TimeProvider time)
        {
            _validator = validator;
            _time = time;
        }

        public EventStatus GetStatus(DateTime matchtime)
        {
            var now = _time.GetLocalNow().DateTime;
            var start = matchtime.AddHours(-2);
            var end = matchtime.AddHours(2);

            if (now >= start && now <= end) return EventStatus.Active;
            if (now > end) return EventStatus.Archived;
            return EventStatus.Upcoming;
        }

        public EventStatus GetTargetStatus(EventLog log, int? currentStatusid)
        {
            if ((EventStatus?)currentStatusid == EventStatus.PendingArchive)
                return ArchivedOrPending(log);

            var timeStatus = GetStatus(log.MatchTime);
            if (timeStatus == EventStatus.Archived)
                return ArchivedOrPending(log);

            return timeStatus;
        }

        public bool CanEditData(EventLog eventlog)
        {
            var status = (EventStatus?)eventlog.Statusid;
            return status == EventStatus.Upcoming ||
                   status == EventStatus.Active ||
                   status == EventStatus.PendingArchive;
        }

        public bool CanAddEvents(EventLog eventlog)
        {
            var status = (EventStatus?)eventlog.Statusid;
            return status == EventStatus.Active || status == EventStatus.PendingArchive;
        }

        public bool CanRemoveEventlog(EventLog eventlog)
        {
            return (EventStatus?)eventlog.Statusid != EventStatus.Archived;
        }

        public bool CanArchive(EventLog eventlog)
        {
            var status = (EventStatus?)eventlog.Statusid;
            return status == EventStatus.Active || status == EventStatus.PendingArchive;
        }

        private EventStatus ArchivedOrPending(EventLog log)
        {
            return _validator.IsLogValidForArchive(log) ? EventStatus.Archived : EventStatus.PendingArchive;
        }
        public bool CanView(EventLog eventlog, int userId, bool isAdmin)
        {
            if (eventlog.Userid == userId) return true;
            return isAdmin && (EventStatus?)eventlog.Statusid == EventStatus.Archived;
        }
    }
}
