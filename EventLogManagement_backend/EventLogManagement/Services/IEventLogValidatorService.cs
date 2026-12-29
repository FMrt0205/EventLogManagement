using EventLogManagement.Models;
namespace EventLogManagement.Services

{
    public interface IEventLogValidatorService
    {
        bool IsLogValidForArchive(EventLog log);
    }
}
