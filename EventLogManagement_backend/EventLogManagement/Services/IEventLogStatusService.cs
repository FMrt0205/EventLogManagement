using EventLogManagement.Enum;
using EventLogManagement.Models;
namespace EventLogManagement.Services
{
    public interface IEventLogStatusService
    {
        EventStatus GetStatus(DateTime matchtime);
        EventStatus GetTargetStatus(EventLog log, int? currentStatusid);
    }
}
