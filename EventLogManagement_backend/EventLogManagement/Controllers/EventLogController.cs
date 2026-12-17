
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



    public class EventLogController : ControllerBase
    {


        private readonly NeondbContext _context;
        private readonly EventLogStatusService _statusService;
        private readonly EventLogValidatorService _validatorService;
        private readonly EventLogValidator _eventLogValidator;
        private readonly EventLogPutValidator _eventlogPutValidator;

        public EventLogController(NeondbContext eventlogdbcontext, EventLogStatusService statusService, EventLogValidatorService validatorService,  EventLogValidator eventlogvalidator, EventLogPutValidator eventlogputvalidator)
        {
            _context = eventlogdbcontext;
            _statusService = statusService;
            _eventLogValidator = eventlogvalidator;
            _eventlogPutValidator = eventlogputvalidator;

        }

        [Authorize(Roles = "User, Admin")]
        [HttpPost]
        public async Task<ActionResult<EventLogManagement.Models.EventLog>> addeventlog(CreateEventLogDto neweventlog)
        {
            if (neweventlog is null)
            {
                return BadRequest();
            }
            else
            {

                var result = _eventLogValidator.Validate(neweventlog);

                if (!result.IsValid)
                {
                    return BadRequest(result.Errors.Select(er => new { er.PropertyName, er.ErrorMessage }));
                }

                var dto = new EventLogManagement.Models.EventLog()
                {
                    CompetitionName = neweventlog.CompetitionName,
                    HomeTeam = neweventlog.HomeTeam,
                    AwayTeam = neweventlog.AwayTeam,
                    MatchTime = neweventlog.MatchTime,
                    SecurityOfficerName = neweventlog.SecurityOfficerName,
                    SecurityOfficerContact = neweventlog.SecurityOfficerContact,
                    OrganizerName = neweventlog.OrganizerName,
                    ChiefOrganizer = neweventlog.ChiefOrganizer,
                    EventLogOfficerName = neweventlog.EventLogOfficerName,
                    EventLogOfficerContact = neweventlog.EventLogOfficerContact,
                    MedicalResponsible = neweventlog.MedicalResponsible,
                    DisasterSafetyResponsible = neweventlog.DisasterSafetyResponsible,
                    PhoneNumber = neweventlog.PhoneNumber,
                    FinalResult = neweventlog.FinalResult,
                    Userid = Int32.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)),
                    Statusid = _statusService.GetStatus(neweventlog.MatchTime)

                };
                if (neweventlog.EventRows != null)
                {
                    foreach (var rowDto in neweventlog.EventRows)
                    {
                        _context.Events.Add(new Event
                        {
                            EventTime = rowDto.EventTime,
                            ReportedBy = rowDto.ReportedBy,
                            EventTimestamp = DateTime.Now,
                            EventDescription = rowDto.EventDescription,
                            ActionBy = rowDto.ActionBy,
                            ResultBy = rowDto.ResultBy,
                            EventLog = dto
                        });
                    }
                }
                _context.EventLogs.Add(dto);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetEventlogbyId), new { id = dto.EventLogid }, dto);
            }
        }
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpadateEventlog(int id, UpdateEventLogDto updatedeventlog)
        {
            var userId = Int32.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var eventlog = await _context.EventLogs
            .Include(e => e.EventRows)
            .FirstOrDefaultAsync(e => e.EventLogid == id && e.Userid == userId);
            if (eventlog is null)
            {
                return NotFound();
            }
            else
            {
                var result = _eventlogPutValidator.Validate(updatedeventlog);
                if (!result.IsValid)
                {
                    return BadRequest(result.Errors.Select(er => new { er.PropertyName, er.ErrorMessage }));
                }
                if (updatedeventlog.MatchTime != eventlog.MatchTime && updatedeventlog.MatchTime < DateTime.Now.Date)
                {
                    return BadRequest("A meccs időpontja nem lehet a múltban.");
                }
                if (_statusService.CanEditData(eventlog))
                {
                    var previousStatusid = eventlog.Statusid;
                    eventlog.CompetitionName = updatedeventlog.CompetitionName;
                    eventlog.HomeTeam = updatedeventlog.HomeTeam;
                    eventlog.AwayTeam = updatedeventlog.AwayTeam;
                    eventlog.MatchTime = updatedeventlog.MatchTime;
                    eventlog.SecurityOfficerName = updatedeventlog.SecurityOfficerName;
                    eventlog.SecurityOfficerContact = updatedeventlog.SecurityOfficerContact;
                    eventlog.OrganizerName = updatedeventlog.OrganizerName;
                    eventlog.ChiefOrganizer = updatedeventlog.ChiefOrganizer;
                    eventlog.EventLogOfficerName = updatedeventlog.EventLogOfficerName;
                    eventlog.EventLogOfficerContact = updatedeventlog.EventLogOfficerContact;
                    eventlog.MedicalResponsible = updatedeventlog.MedicalResponsible;
                    eventlog.DisasterSafetyResponsible = updatedeventlog.DisasterSafetyResponsible;
                    eventlog.PhoneNumber = updatedeventlog.PhoneNumber;
                    eventlog.FinalResult = updatedeventlog.FinalResult;
                    eventlog.Statusid = _statusService.GetTargetStatus(eventlog, previousStatusid);
                    if (eventlog.EventRows != null)
                    {
                        _context.Events.RemoveRange(eventlog.EventRows);
                    }
                    if (updatedeventlog.EventRows != null)
                    {
                        foreach (var rowDto in updatedeventlog.EventRows)
                        {
                            var ujSor = new EventLogManagement.Models.Event
                            {
                                EventTime = rowDto.EventTime,
                                ReportedBy = rowDto.ReportedBy,
                                EventDescription = rowDto.EventDescription,
                                ActionBy = rowDto.ActionBy,
                                ResultBy = rowDto.ResultBy,
                                EventLogid = id
                            };
                            _context.Events.Add(ujSor);
                        }
                    }

                    await _context.SaveChangesAsync();

                    return NoContent();

                }
                else
                {
                    return BadRequest("Nem lehet módosítani a verseny adatait, mert a mérkőzés már véget ért.");
                }



            }
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEventlog(int id)
        {
            var userId = Int32.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var eventlog = await _context.EventLogs
                .Include(e => e.EventRows)
                .FirstOrDefaultAsync(e => e.EventLogid == id && e.Userid == userId);

            if (eventlog is null)
            {
                return NotFound();
            }

            if (_statusService.CanRemoveEventlog(eventlog))
            {
                if (eventlog.EventRows != null && eventlog.EventRows.Any())
                {
                    _context.Events.RemoveRange(eventlog.EventRows);
                }

                _context.Remove(eventlog);

                await _context.SaveChangesAsync();
                return NoContent();
            }
            else
            {
                return BadRequest("Archivált eseménynaplót nem lehet törölni!");
            }
        }


        [Authorize]
        [HttpGet("eventlogs")]
        public async Task<ActionResult<List<Models.EventLog>>> EventGetAll(string? status)
        {
            try
            {
                var userId = Int32.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

                var isAdmin = User.IsInRole("Admin");
                var query = _context.EventLogs.Include(e => e.Status).AsQueryable();

                query = isAdmin
                    ? query.Where(e => e.Userid == userId || e.Statusid == 3)
                    : query.Where(e => e.Userid == userId);

                if (!string.IsNullOrEmpty(status))
                {
                    if (status == "active")
                    {
                        query = query.Where(e => e.Statusid == 4 || e.Statusid == 2);
                    }
                    else
                    {
                        query = query.Where(e => e.Status.EventLogStatus == status);
                    }
                    
                }

                var dto = await query.Select(e => new EventLogDTO()
                {
                    EventLogid = e.EventLogid,
                    CompetitionName = e.CompetitionName,
                    HomeTeam = e.HomeTeam,
                    AwayTeam = e.AwayTeam,
                    MatchTime = e.MatchTime,
                    Statusid = e.Statusid,
                    FinalResult = e.FinalResult
                }).ToListAsync();



                return Ok(dto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpGet("{id}")]

        public async Task<ActionResult<Models.EventLog>> GetEventlogbyId(int id)
        {
            var userId = Int32.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var isAdmin = User.IsInRole("Admin");
            var eventlog = await _context.EventLogs
        .Include(e => e.EventRows)
        .FirstOrDefaultAsync(e => e.EventLogid == id);
            if (eventlog is null) return NotFound();
            if (isAdmin && eventlog.Statusid == 3) return Ok(eventlog);
            if (eventlog.Userid != userId) return Forbid();
            return Ok(eventlog);
        }
        [Authorize]
        [HttpGet("all")]
        public async Task<ActionResult<List<Models.EventLog>>> GetAllEventlogs()
        {
            var userId = Int32.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var isAdmin = User.IsInRole("Admin");
            var eventlogs = isAdmin
                ? await _context.EventLogs.Where(e => e.Userid == userId || e.Statusid == 3).ToListAsync()
                : await _context.EventLogs.Where(e => e.Userid == userId).ToListAsync();
            return Ok(eventlogs);
        }

        [Authorize]
        [HttpPut("{id}/archive")]
        public async Task<IActionResult> ArchiveEventlog(int id)
        {
            var userId = Int32.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var eventlog = await _context.EventLogs
                .FirstOrDefaultAsync(e => e.EventLogid == id && e.Userid == userId);

            if (eventlog is null)
            {
                return NotFound();
            }

            if (eventlog.Statusid == 1) return BadRequest("A mérkőzés még nem kezdődött el.");
            if (eventlog.Statusid == 3) return BadRequest("A napló már archiválva van.");
            if (eventlog.Statusid != 2 && eventlog.Statusid != 4)
                return BadRequest("A naplót ebben a státuszban nem lehet archiválni.");

            if (_validatorService.IsLogValidForArchive(eventlog))
            {
                eventlog.Statusid = 3;
            }
            else
            {
                eventlog.Statusid = 4;
            }

            await _context.SaveChangesAsync();
            return NoContent();
        }





        [Authorize]

        [HttpGet("events/{eventlogid}")]
        public async Task<ActionResult<List<Event>>> getEventsByEventLogId(int eventlogid)
        {
            var userId = Int32.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var isAdmin = User.IsInRole("Admin");

            var eventlog = await _context.EventLogs
                .Include(e => e.EventRows)
                .Where(e => e.EventLogid == eventlogid)
                .FirstOrDefaultAsync();
            if (eventlog is null) return NotFound();
            if (isAdmin && eventlog.Statusid == 3) return Ok(eventlog.EventRows);
            if (eventlog.Userid != userId) return Forbid();
            return Ok(eventlog.EventRows);
        }

        [Authorize]
        [HttpGet("search")]
        public async Task<ActionResult<List<Models.EventLog>>> SearchEventLogs(string? awayteam, string? competitionName, DateTime? matchtime)
        {
            var userId = Int32.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var isAdmin = User.IsInRole("Admin");
            var query = _context.EventLogs.AsQueryable();
            query = isAdmin
                ? query.Where(e => e.Userid == userId || e.Statusid == 3)
                : query.Where(e => e.Userid == userId);
            if (!string.IsNullOrEmpty(awayteam))
            {
                query = query.Where(e => e.AwayTeam.Contains(awayteam));
            }
            if (!string.IsNullOrEmpty(competitionName))
            {
                query = query.Where(e => e.CompetitionName.Contains(competitionName));
            }
            if (matchtime.HasValue)
            {
                query = query.Where(e => e.MatchTime.Date == matchtime.Value.Date);
            }
            var eventlogs = await query.ToListAsync();
            return Ok(eventlogs);

        }
    }
}
