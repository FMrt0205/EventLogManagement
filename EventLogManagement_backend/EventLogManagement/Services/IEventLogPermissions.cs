using EventLogManagement.Models;
namespace EventLogManagement.Services
{
    public interface IEventLogPermissions
    {
        bool CanEditData(EventLog eventlog);
        bool CanAddEvents(EventLog eventlog);
        bool CanRemoveEventlog(EventLog eventlog);
        bool CanArchive(EventLog eventlog);
        bool CanView(EventLog eventlog, int userId, bool isAdmin);
    }
}
