using EventLogManagement.Models;
using Microsoft.EntityFrameworkCore;
using Event = EventLogManagement.Models.Event;

namespace EventLogManagement.Repositories
{
    public class EventRepository : IEventRepository
    {
        private readonly NeondbContext _context;

        public EventRepository(NeondbContext context)
        {
            _context = context;
        }

        public Task<Event?> GetWithLogAsync(int id)
        {
            return _context.Events
                .Include(e => e.EventLog)
                .FirstOrDefaultAsync(e => e.Eventid == id);
        }

        public void Add(Event ev)
        {
            _context.Events.Add(ev);
        }

        public void Remove(Event ev)
        {
            _context.Events.Remove(ev);
        }

        public Task SaveChangesAsync()
        {
            return _context.SaveChangesAsync();
        }
    }
}
