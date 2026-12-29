using EventLogManagement.DTO;
using EventLogManagement.Enum;
using EventLogManagement.Repositories;
using Event = EventLogManagement.Models.Event;
using EventLog = EventLogManagement.Models.EventLog;

namespace EventLogManagement.Services
{
    public class EventLogService : IEventLogService
    {
        private readonly IEventLogRepository _repository;
        private readonly IEventLogStatusService _statusService;
        private readonly IEventLogPermissions _permissions;
        private readonly IEventLogValidatorService _validator;
        private readonly TimeProvider _time;

        public EventLogService(IEventLogRepository repository,
                               IEventLogStatusService statusService,
                               IEventLogPermissions permissions,
                               IEventLogValidatorService validator,
                               TimeProvider time)
        {
            _repository = repository;
            _statusService = statusService;
            _permissions = permissions;
            _validator = validator;
            _time = time;
        }

        public async Task<EventLog> CreateAsync(CreateEventLogDto dto, int userId)
        {
            var now = _time.GetLocalNow().DateTime;

            var log = new EventLog()
            {
                CompetitionName = dto.CompetitionName,
                HomeTeam = dto.HomeTeam,
                AwayTeam = dto.AwayTeam,
                MatchTime = dto.MatchTime,
                SecurityOfficerName = dto.SecurityOfficerName,
                SecurityOfficerContact = dto.SecurityOfficerContact,
                OrganizerName = dto.OrganizerName,
                ChiefOrganizer = dto.ChiefOrganizer,
                EventLogOfficerName = dto.EventLogOfficerName,
                EventLogOfficerContact = dto.EventLogOfficerContact,
                MedicalOrganization = dto.MedicalOrganization,
                MedicalResponsible = dto.MedicalResponsible,
                DisasterSafetyOrganization = dto.DisasterSafetyOrganization,
                DisasterSafetyResponsible = dto.DisasterSafetyResponsible,
                PhoneNumber = dto.PhoneNumber,
                FinalResult = dto.FinalResult,
                Userid = userId
            };

            log.Statusid = (int)_statusService.GetTargetStatus(log, null);

            if (dto.EventRows != null)
            {
                log.EventRows = dto.EventRows.Select(row => new Event
                {
                    EventTime = row.EventTime,
                    ReportedBy = row.ReportedBy,
                    EventTimestamp = now,
                    EventDescription = row.EventDescription,
                    ActionBy = row.ActionBy,
                    ResultBy = row.ResultBy
                }).ToList();
            }

            _repository.Add(log);
            await _repository.SaveChangesAsync();
            return log;
        }

        public async Task<ServiceResult> UpdateAsync(int id, UpdateEventLogDto dto, int userId)
        {
            var log = await _repository.GetOwnedAsync(id, userId, includeEvents: true);
            if (log is null) return ServiceResult.NotFound();

            var today = _time.GetLocalNow().Date;
            if (dto.MatchTime != log.MatchTime && dto.MatchTime < today)
                return ServiceResult.BadRequest("A meccs időpontja nem lehet a múltban.");

            if (!_permissions.CanEditData(log))
                return ServiceResult.BadRequest("Nem lehet módosítani a verseny adatait, mert a mérkőzés már véget ért.");

            var previousStatusid = log.Statusid;
            log.CompetitionName = dto.CompetitionName;
            log.HomeTeam = dto.HomeTeam;
            log.AwayTeam = dto.AwayTeam;
            log.MatchTime = dto.MatchTime;
            log.SecurityOfficerName = dto.SecurityOfficerName;
            log.SecurityOfficerContact = dto.SecurityOfficerContact;
            log.OrganizerName = dto.OrganizerName;
            log.ChiefOrganizer = dto.ChiefOrganizer;
            log.EventLogOfficerName = dto.EventLogOfficerName;
            log.EventLogOfficerContact = dto.EventLogOfficerContact;
            log.MedicalOrganization = dto.MedicalOrganization;
            log.MedicalResponsible = dto.MedicalResponsible;
            log.DisasterSafetyOrganization = dto.DisasterSafetyOrganization;
            log.DisasterSafetyResponsible = dto.DisasterSafetyResponsible;
            log.PhoneNumber = dto.PhoneNumber;
            log.FinalResult = dto.FinalResult;
            log.Statusid = (int)_statusService.GetTargetStatus(log, previousStatusid);

            if (dto.EventRows != null)
            {
                var newRows = dto.EventRows.Select(row => new Event
                {
                    EventTime = row.EventTime,
                    ReportedBy = row.ReportedBy,
                    EventDescription = row.EventDescription,
                    ActionBy = row.ActionBy,
                    ResultBy = row.ResultBy
                });
                _repository.ReplaceEvents(log, newRows);
            }

            await _repository.SaveChangesAsync();
            return ServiceResult.Ok();
        }

        public async Task<ServiceResult> DeleteAsync(int id, int userId)
        {
            var log = await _repository.GetOwnedAsync(id, userId, includeEvents: true);
            if (log is null) return ServiceResult.NotFound();

            if (!_permissions.CanRemoveEventlog(log))
                return ServiceResult.BadRequest("Archivált eseménynaplót nem lehet törölni!");

            _repository.Remove(log);
            await _repository.SaveChangesAsync();
            return ServiceResult.Ok();
        }

        public async Task<ServiceResult> ArchiveAsync(int id, int userId)
        {
            var log = await _repository.GetOwnedAsync(id, userId);
            if (log is null) return ServiceResult.NotFound();

            var currentStatus = (EventStatus?)log.Statusid;
            if (currentStatus == EventStatus.Upcoming) return ServiceResult.BadRequest("A mérkőzés még nem kezdődött el.");
            if (currentStatus == EventStatus.Archived) return ServiceResult.BadRequest("A napló már archiválva van.");
            if (!_permissions.CanArchive(log)) return ServiceResult.BadRequest("A naplót ebben a státuszban nem lehet archiválni.");

            if (!_validator.IsLogValidForArchive(log))
            {
                log.Statusid = (int)EventStatus.PendingArchive;
                await _repository.SaveChangesAsync();
                return ServiceResult.BadRequest("Hiányos adatok miatt a napló nem zárható le, lezárásra vár. Kérlek töltsd ki a hiányzó adatokat!");
            }

            log.Statusid = (int)EventStatus.Archived;
            await _repository.SaveChangesAsync();
            return ServiceResult.Ok();
        }

        public async Task<ServiceResult<EventLog>> GetByIdAsync(int id, int userId, bool isAdmin)
        {
            var log = await _repository.GetByIdAsync(id, includeEvents: true);
            if (log is null) return ServiceResult<EventLog>.NotFound();
            if (!_permissions.CanView(log, userId, isAdmin)) return ServiceResult<EventLog>.Forbidden();

            return ServiceResult<EventLog>.Ok(log);
        }

        public async Task<ServiceResult<IEnumerable<Event>>> GetEventsAsync(int eventLogId, int userId, bool isAdmin)
        {
            var log = await _repository.GetByIdAsync(eventLogId, includeEvents: true);
            if (log is null) return ServiceResult<IEnumerable<Event>>.NotFound();
            if (!_permissions.CanView(log, userId, isAdmin)) return ServiceResult<IEnumerable<Event>>.Forbidden();

            return ServiceResult<IEnumerable<Event>>.Ok(log.EventRows);
        }

        public Task<List<EventLogDTO>> GetSummariesAsync(int userId, bool isAdmin, string? status)
        {
            return _repository.GetVisibleSummariesAsync(userId, isAdmin, status);
        }

        public Task<List<EventLog>> GetAllAsync(int userId, bool isAdmin)
        {
            return _repository.GetVisibleAsync(userId, isAdmin);
        }

        public Task<List<EventLogDTO>> SearchAsync(int userId, bool isAdmin, string? status, string? awayTeam, string? competitionName, DateTime? matchDate)
        {
            return _repository.SearchVisibleAsync(userId, isAdmin, status, awayTeam, competitionName, matchDate);
        }
    }
}
