using EventLogManagement.DTO;
using EventLogManagement.Repositories;
using Event = EventLogManagement.Models.Event;

namespace EventLogManagement.Services
{
    public class EventService : IEventService
    {
        private readonly IEventRepository _events;
        private readonly IEventLogRepository _eventLogs;
        private readonly IEventLogPermissions _permissions;
        private readonly TimeProvider _time;

        public EventService(IEventRepository events,
                            IEventLogRepository eventLogs,
                            IEventLogPermissions permissions,
                            TimeProvider time)
        {
            _events = events;
            _eventLogs = eventLogs;
            _permissions = permissions;
            _time = time;
        }

        public async Task<ServiceResult<Event>> GetByIdAsync(int id, int userId, bool isAdmin)
        {
            var ev = await _events.GetWithLogAsync(id);
            if (ev is null) return ServiceResult<Event>.NotFound();
            if (!_permissions.CanView(ev.EventLog, userId, isAdmin)) return ServiceResult<Event>.Forbidden();

            return ServiceResult<Event>.Ok(ev);
        }

        public async Task<ServiceResult<Event>> CreateAsync(CreateEventDto dto, int userId)
        {

            if (dto.EventLogid is null)
                return ServiceResult<Event>.BadRequest("Hiányzik a napló azonosítója.");

            var log = await _eventLogs.GetOwnedAsync(dto.EventLogid.Value, userId);
            if (log is null) return ServiceResult<Event>.Forbidden();

            if (!_permissions.CanAddEvents(log))
                return ServiceResult<Event>.BadRequest("a mérkőzés még nem kezdődött el.");

            var ev = new Event()
            {
                EventDescription = dto.EventDescription,
                EventTime = dto.EventTime,
                EventTimestamp = _time.GetLocalNow().DateTime,
                ReportedBy = dto.ReportedBy,
                ActionBy = dto.ActionBy,
                ResultBy = dto.ResultBy,
                EventLogid = dto.EventLogid
            };

            _events.Add(ev);
            await _events.SaveChangesAsync();
            return ServiceResult<Event>.Ok(ev);
        }

        public async Task<ServiceResult> UpdateAsync(int id, UpdateEventDto dto, int userId)
        {
            var ev = await _events.GetWithLogAsync(id);
            if (ev is null) return ServiceResult.NotFound();
            if (ev.EventLog.Userid != userId) return ServiceResult.Forbidden();

            if (!_permissions.CanAddEvents(ev.EventLog))
                return ServiceResult.BadRequest("a mérkőzés még nem kezdődött el, vagy már véget ért.");

            ev.EventDescription = dto.EventDescription;
            ev.EventTime = dto.EventTime;
            ev.ReportedBy = dto.ReportedBy;
            ev.ActionBy = dto.ActionBy;
            ev.ResultBy = dto.ResultBy;

            await _events.SaveChangesAsync();
            return ServiceResult.Ok();
        }

        public async Task<ServiceResult> DeleteAsync(int id, int userId)
        {
            var ev = await _events.GetWithLogAsync(id);
            if (ev is null) return ServiceResult.NotFound();
            if (ev.EventLog.Userid != userId) return ServiceResult.Forbidden();

            if (!_permissions.CanAddEvents(ev.EventLog))
                return ServiceResult.BadRequest("a mérkőzés még nem kezdődött el, vagy már véget ért.");

            _events.Remove(ev);
            await _events.SaveChangesAsync();
            return ServiceResult.Ok();
        }
    }
}
