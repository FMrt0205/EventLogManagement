using EventLogManagement.DTO;
using EventLogManagement.Enum;
using EventLogManagement.Models;
using Microsoft.EntityFrameworkCore;
using Event = EventLogManagement.Models.Event;
using EventLog = EventLogManagement.Models.EventLog;

namespace EventLogManagement.Repositories
{
    public class EventLogRepository : IEventLogRepository
    {
        private readonly NeondbContext _context;

        public EventLogRepository(NeondbContext context)
        {
            _context = context;
        }

        public async Task<EventLog?> GetByIdAsync(int id, bool includeEvents = false)
        {
            var query = _context.EventLogs.AsQueryable();
            if (includeEvents)
                query = query.Include(e => e.EventRows);

            return await query.FirstOrDefaultAsync(e => e.EventLogid == id);
        }

        public async Task<EventLog?> GetOwnedAsync(int id, int userId, bool includeEvents = false)
        {
            var query = _context.EventLogs.AsQueryable();
            if (includeEvents)
                query = query.Include(e => e.EventRows);

            return await query.FirstOrDefaultAsync(e => e.EventLogid == id && e.Userid == userId);
        }

        public Task<List<EventLog>> GetVisibleAsync(int userId, bool isAdmin)
        {
            return VisibleTo(userId, isAdmin).ToListAsync();
        }

        public Task<List<EventLogDTO>> GetVisibleSummariesAsync(int userId, bool isAdmin, string? status)
        {
            var query = ApplyStatus(VisibleTo(userId, isAdmin), status);
            return ToSummaries(query).ToListAsync();
        }

        public Task<List<EventLogDTO>> SearchVisibleAsync(int userId, bool isAdmin, string? status, string? awayTeam, string? competitionName, DateTime? matchDate)
        {
            var query = ApplyStatus(VisibleTo(userId, isAdmin), status);

            if (!string.IsNullOrWhiteSpace(awayTeam))
            {
                var pattern = $"%{awayTeam.Trim()}%";
                query = query.Where(e => EF.Functions.ILike(e.AwayTeam, pattern));
            }

            if (!string.IsNullOrWhiteSpace(competitionName))
            {
                var pattern = $"%{competitionName.Trim()}%";
                query = query.Where(e => EF.Functions.ILike(e.CompetitionName, pattern));
            }

            if (matchDate.HasValue)
            {
                var from = matchDate.Value.Date;
                var to = from.AddDays(1);
                query = query.Where(e => e.MatchTime >= from && e.MatchTime < to);
            }

            return ToSummaries(query).ToListAsync();
        }

        public Task<List<EventLog>> GetOpenAsync(CancellationToken cancellationToken = default)
        {
            var upcoming = (int)EventStatus.Upcoming;
            var active = (int)EventStatus.Active;
            var pendingArchive = (int)EventStatus.PendingArchive;

            return _context.EventLogs
                .Where(e => e.Statusid == upcoming || e.Statusid == active || e.Statusid == pendingArchive)
                .ToListAsync(cancellationToken);
        }

        public void Add(EventLog log)
        {
            _context.EventLogs.Add(log);
        }

        public void ReplaceEvents(EventLog log, IEnumerable<Event> newRows)
        {
            if (log.EventRows != null)
                _context.Events.RemoveRange(log.EventRows);

            foreach (var row in newRows)
            {
                row.EventLogid = log.EventLogid;
                _context.Events.Add(row);
            }
        }

        public void Remove(EventLog log)
        {
            if (log.EventRows != null && log.EventRows.Any())
                _context.Events.RemoveRange(log.EventRows);

            _context.EventLogs.Remove(log);
        }

        public void DiscardChanges(EventLog log)
        {
            _context.Entry(log).State = EntityState.Detached;
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return _context.SaveChangesAsync(cancellationToken);
        }

        private IQueryable<EventLog> ApplyStatus(IQueryable<EventLog> query, string? status)
        {
            if (string.IsNullOrEmpty(status))
                return query;

            if (status == "active")
            {
                var activeId = (int)EventStatus.Active;
                var pendingArchiveId = (int)EventStatus.PendingArchive;
                return query.Where(e => e.Statusid == activeId || e.Statusid == pendingArchiveId);
            }

            return query.Where(e => e.Status.EventLogStatus == status);
        }

        private static IQueryable<EventLogDTO> ToSummaries(IQueryable<EventLog> query)
        {
            return query
                .OrderBy(e => e.MatchTime)
                .Select(e => new EventLogDTO()
                {
                    EventLogid = e.EventLogid,
                    CompetitionName = e.CompetitionName,
                    HomeTeam = e.HomeTeam,
                    AwayTeam = e.AwayTeam,
                    MatchTime = e.MatchTime,
                    Statusid = e.Statusid,
                    FinalResult = e.FinalResult
                });
        }

        private IQueryable<EventLog> VisibleTo(int userId, bool isAdmin)
        {
            var archivedId = (int)EventStatus.Archived;
            return isAdmin
                ? _context.EventLogs.Where(e => e.Userid == userId || e.Statusid == archivedId)
                : _context.EventLogs.Where(e => e.Userid == userId);
        }
    }
}
