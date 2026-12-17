using EventLogManagement.Models;
namespace EventLogManagement.Services
{
    public class EventLogStatusService
    {
        private readonly EventLogValidatorService _validator;

        public EventLogStatusService(EventLogValidatorService validator)
        {
            _validator = validator;
        }

        public int GetStatus(DateTime matchtime)
        {
            var now = DateTime.Now;
            var start = matchtime.AddHours(-2);
            var end = matchtime.AddHours(2);

            if (now >= start && now <= end) return 2;
            if (now > end) return 3;
            return 1;
        }

        public int GetTargetStatus(EventLog log, int? currentStatusid)
        {
            if (currentStatusid == 4)
                return _validator.IsLogValidForArchive(log) ? 3 : 4;

            var timeStatus = GetStatus(log.MatchTime);
            if (timeStatus == 3)
                return _validator.IsLogValidForArchive(log) ? 3 : 4;

            return timeStatus;
        }

        public bool CanEditData(EventLog eventlog)
        {
            return eventlog.Statusid == 1 ||
                   eventlog.Statusid == 2 ||
                   eventlog.Statusid == 4;
        }

        public bool CanAddEvents(EventLog eventlog)
        {
            return eventlog.Statusid == 2 || eventlog.Statusid == 4;
        }
        public bool CanRemoveEventlog(EventLog eventlog)
        {
            return eventlog.Statusid != 3;
        }
    }
}
