using EventLogManagement.DTO;
using Event = EventLogManagement.Models.Event;
using EventLog = EventLogManagement.Models.EventLog;

namespace EventLogManagement.Repositories
{
    public interface IEventLogRepository
    {
        Task<EventLog?> GetByIdAsync(int id, bool includeEvents = false);

        Task<EventLog?> GetOwnedAsync(int id, int userId, bool includeEvents = false);

        Task<List<EventLog>> GetVisibleAsync(int userId, bool isAdmin);
        Task<List<EventLogDTO>> GetVisibleSummariesAsync(int userId, bool isAdmin, string? status);
        Task<List<EventLogDTO>> SearchVisibleAsync(int userId, bool isAdmin, string? status, string? awayTeam, string? competitionName, DateTime? matchDate);

        Task<List<EventLog>> GetOpenAsync(CancellationToken cancellationToken = default);
        void DiscardChanges(EventLog log);

        Task SaveChangesAsync(CancellationToken cancellationToken = default);

        void Add(EventLog log);
        void ReplaceEvents(EventLog log, IEnumerable<Event> newRows);
        void Remove(EventLog log);

    }
}
