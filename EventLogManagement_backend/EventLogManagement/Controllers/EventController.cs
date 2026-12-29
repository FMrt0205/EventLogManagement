using EventLogManagement.DataValidator;
using EventLogManagement.DTO;
using EventLogManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Event = EventLogManagement.Models.Event;

namespace EventLogManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventController : ApiControllerBase
    {
        private readonly IEventService _eventService;
        private readonly EventValidator _eventValidator;
        private readonly EventPutValidator _eventPutValidator;

        public EventController(IEventService eventService, EventValidator eventValidator, EventPutValidator eventPutValidator)
        {
            _eventService = eventService;
            _eventValidator = eventValidator;
            _eventPutValidator = eventPutValidator;
        }

        [Authorize]
        [HttpGet("all/{id}")]
        public async Task<ActionResult<Event>> GetEventbyId(int id)
        {
            return ToActionResult(await _eventService.GetByIdAsync(id, CurrentUserId, IsAdmin));
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<Event>> addevent(CreateEventDto newevent)
        {
            if (newevent is null) return BadRequest();

            var validation = await _eventValidator.ValidateAsync(newevent);
            if (!validation.IsValid)
                return BadRequest(validation.Errors.Select(er => new { er.PropertyName, er.ErrorMessage }));

            var result = await _eventService.CreateAsync(newevent, CurrentUserId);
            if (!result.IsSuccess) return ToActionResult((ServiceResult)result);

            return CreatedAtAction(nameof(GetEventbyId), new { id = result.Data!.Eventid }, result.Data);
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpadateEvent(int id, UpdateEventDto updatedevent)
        {
            var validation = await _eventPutValidator.ValidateAsync(updatedevent);
            if (!validation.IsValid)
                return BadRequest(validation.Errors.Select(er => new { er.PropertyName, er.ErrorMessage }));

            return ToActionResult(await _eventService.UpdateAsync(id, updatedevent, CurrentUserId));
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEvent(int id)
        {
            return ToActionResult(await _eventService.DeleteAsync(id, CurrentUserId));
        }
    }
}
