
using EventLogManagement.Services;
using EventLogManagement.DataValidator;
using EventLogManagement.DTO;
using EventLogManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Security.Claims;

namespace EventLogManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventController : ControllerBase
    {
        private readonly NeondbContext _context;
        private readonly EventLogStatusService _statusService;
        private readonly EventValidator _eventValidator;
        private readonly EventPutValidator _eventPutValidator;


        public EventController(NeondbContext context, EventLogStatusService statusService, EventValidator eventValidator, EventPutValidator eventPutValidator)
        {
            _context = context;
            _statusService = statusService;
            _eventValidator = eventValidator;
            _eventPutValidator = eventPutValidator;
        }
        [Authorize]
        [HttpGet("all/{id}")]
        public async Task<ActionResult<Event>> GetEventbyId(int id)
        {
            var userId = Int32.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var isAdmin = User.IsInRole("Admin");
            var events = await _context.Events.Include(e => e.EventLog).FirstOrDefaultAsync(e => e.Eventid == id);

               if (events is null) return NotFound();

                if (isAdmin && events.EventLog.Statusid == 3) return Ok(events);
    if (events.EventLog.Userid != userId) return Forbid();

    return Ok(events);
        }







        [Authorize]
        [HttpPost]
        public async Task<ActionResult<Event>> addevent(CreateEventDto newevent)
        {
            if (newevent is null)
            {
                return BadRequest();
            }
            else
            {
                var userId = Int32.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var eventlog = await _context.EventLogs
                    .FirstOrDefaultAsync(e => e.EventLogid == newevent.EventLogid && e.Userid == userId);
                if (eventlog is null) return Forbid();
                var result = _eventValidator.Validate(newevent);
                if (!result.IsValid)
                {
                    return BadRequest(result.Errors.Select(er => new { er.PropertyName, er.ErrorMessage }));
                }

                
            
                var entity = new Event()
                {
                    EventDescription = newevent.EventDescription,
                    EventTime = newevent.EventTime,
                    EventTimestamp = DateTime.Now,
                    ReportedBy = newevent.ReportedBy,
                    ActionBy = newevent.ActionBy,
                    ResultBy = newevent.ResultBy,
                    EventLogid = newevent.EventLogid};
                if (!_statusService.CanAddEvents(eventlog))
                {
                    return BadRequest("a mérkőzés még nem kezdődött el.");
                }
            
                
                _context.Events.Add(entity);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetEventbyId), new { id = entity.Eventid }, entity);
            
        }}
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpadateEvent(int id, UpdateEventDto updatedevent)
        {
            var userId = Int32.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var eventItem = await _context.Events
                .Include(e => e.EventLog)
                .FirstOrDefaultAsync(e => e.Eventid == id);

            if (eventItem is null) return NotFound();
            if (eventItem.EventLog.Userid != userId) return Forbid();
            else
            {
                var result = _eventPutValidator.Validate(updatedevent);
                if (!result.IsValid)
                {
                    return BadRequest(result.Errors.Select(er => new { er.PropertyName, er.ErrorMessage }));
                }
                eventItem.EventDescription = updatedevent.EventDescription;
                eventItem.EventTime = updatedevent.EventTime;
                eventItem.ReportedBy = updatedevent.ReportedBy;
                eventItem.ActionBy = updatedevent.ActionBy;
                eventItem.ResultBy = updatedevent.ResultBy;
                if (!_statusService.CanAddEvents(eventItem.EventLog))
                {
                    return BadRequest("a mérkőzés még nem kezdődött el, vagy már véget ért.");
                }

                await _context.SaveChangesAsync();

                return NoContent();

            }
        }
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEvent(int id)
        {
            var userId = Int32.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var eventItem = await _context.Events
                .Include(e => e.EventLog)
                .FirstOrDefaultAsync(e => e.Eventid == id);

            if (eventItem is null) return NotFound();
            if (eventItem.EventLog.Userid != userId) return Forbid();

            else
            {
                if (!_statusService.CanAddEvents(eventItem.EventLog))
                {
                    return BadRequest("a mérkőzés még nem kezdődött el, vagy már véget ért.");
                }
                _context.Remove(eventItem);
               await  _context.SaveChangesAsync();
                return NoContent();
            }
        }





    }
}
