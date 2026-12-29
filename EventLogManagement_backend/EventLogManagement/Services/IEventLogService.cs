using EventLogManagement.DTO;
using Event = EventLogManagement.Models.Event;
using EventLog = EventLogManagement.Models.EventLog;

namespace EventLogManagement.Services
{
    public interface IEventLogService
    {
        Task<EventLog> CreateAsync(CreateEventLogDto dto, int userId);
        Task<ServiceResult> UpdateAsync(int id, UpdateEventLogDto dto, int userId);
        Task<ServiceResult> DeleteAsync(int id, int userId);
        Task<ServiceResult> ArchiveAsync(int id, int userId);

        Task<ServiceResult<EventLog>> GetByIdAsync(int id, int userId, bool isAdmin);
        Task<ServiceResult<IEnumerable<Event>>> GetEventsAsync(int eventLogId, int userId, bool isAdmin);
        Task<List<EventLogDTO>> GetSummariesAsync(int userId, bool isAdmin, string? status);
        Task<List<EventLog>> GetAllAsync(int userId, bool isAdmin);
        Task<List<EventLogDTO>> SearchAsync(int userId, bool isAdmin, string? status, string? awayTeam, string? competitionName, DateTime? matchDate);
    }
}
