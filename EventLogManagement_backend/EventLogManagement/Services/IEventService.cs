using EventLogManagement.DTO;
using Event = EventLogManagement.Models.Event;

namespace EventLogManagement.Services
{
    public interface IEventService
    {
        Task<ServiceResult<Event>> GetByIdAsync(int id, int userId, bool isAdmin);
        Task<ServiceResult<Event>> CreateAsync(CreateEventDto dto, int userId);
        Task<ServiceResult> UpdateAsync(int id, UpdateEventDto dto, int userId);
        Task<ServiceResult> DeleteAsync(int id, int userId);
    }
}
