using EventLogManagement.DataValidator;
using EventLogManagement.DTO;
using EventLogManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Event = EventLogManagement.Models.Event;
using EventLog = EventLogManagement.Models.EventLog;

namespace EventLogManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventLogController : ApiControllerBase
    {
        private readonly IEventLogService _eventLogService;
        private readonly EventLogValidator _eventLogValidator;
        private readonly EventLogPutValidator _eventlogPutValidator;

        public EventLogController(IEventLogService eventLogService,
                                  EventLogValidator eventlogvalidator,
                                  EventLogPutValidator eventlogputvalidator)
        {
            _eventLogService = eventLogService;
            _eventLogValidator = eventlogvalidator;
            _eventlogPutValidator = eventlogputvalidator;
        }

        [Authorize(Roles = "User, Admin")]
        [HttpPost]
        public async Task<ActionResult<EventLog>> addeventlog(CreateEventLogDto neweventlog)
        {
            if (neweventlog is null) return BadRequest();

            var result = await _eventLogValidator.ValidateAsync(neweventlog);
            if (!result.IsValid)
                return BadRequest(result.Errors.Select(er => new { er.PropertyName, er.ErrorMessage }));

            var created = await _eventLogService.CreateAsync(neweventlog, CurrentUserId);
            return CreatedAtAction(nameof(GetEventlogbyId), new { id = created.EventLogid }, created);
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpadateEventlog(int id, UpdateEventLogDto updatedeventlog)
        {
            var result = await _eventlogPutValidator.ValidateAsync(updatedeventlog);
            if (!result.IsValid)
                return BadRequest(result.Errors.Select(er => new { er.PropertyName, er.ErrorMessage }));

            return ToActionResult(await _eventLogService.UpdateAsync(id, updatedeventlog, CurrentUserId));
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEventlog(int id)
        {
            return ToActionResult(await _eventLogService.DeleteAsync(id, CurrentUserId));
        }

        [Authorize]
        [HttpGet("eventlogs")]
        public async Task<ActionResult<List<EventLogDTO>>> EventGetAll(string? status)
        {
            return Ok(await _eventLogService.GetSummariesAsync(CurrentUserId, IsAdmin, status));
        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<EventLog>> GetEventlogbyId(int id)
        {
            return ToActionResult(await _eventLogService.GetByIdAsync(id, CurrentUserId, IsAdmin));
        }

        [Authorize]
        [HttpGet("all")]
        public async Task<ActionResult<List<EventLog>>> GetAllEventlogs()
        {
            return Ok(await _eventLogService.GetAllAsync(CurrentUserId, IsAdmin));
        }

        [Authorize]
        [HttpPut("{id}/archive")]
        public async Task<IActionResult> ArchiveEventlog(int id)
        {
            return ToActionResult(await _eventLogService.ArchiveAsync(id, CurrentUserId));
        }

        [Authorize]
        [HttpGet("events/{eventlogid}")]
        public async Task<ActionResult<IEnumerable<Event>>> getEventsByEventLogId(int eventlogid)
        {
            return ToActionResult(await _eventLogService.GetEventsAsync(eventlogid, CurrentUserId, IsAdmin));
        }

        [Authorize]
        [HttpGet("search")]
        public async Task<ActionResult<List<EventLogDTO>>> SearchEventLogs(string? status, string? awayteam, string? competitionName, DateTime? matchtime)
        {
            return Ok(await _eventLogService.SearchAsync(CurrentUserId, IsAdmin, status, awayteam, competitionName, matchtime));
        }

    }
}
