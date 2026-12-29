using Event = EventLogManagement.Models.Event;

namespace EventLogManagement.Repositories
{
    public interface IEventRepository
    {
        Task<Event?> GetWithLogAsync(int id);
        void Add(Event ev);
        void Remove(Event ev);
        Task SaveChangesAsync();
    }
}
