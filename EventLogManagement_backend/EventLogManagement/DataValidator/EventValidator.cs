using EventLogManagement.DTO;
using EventLogManagement.Repositories;
using EventLogManagement.Services;
using FluentValidation;

namespace EventLogManagement.DataValidator
{
    public class EventValidator : AbstractValidator<CreateEventDto>
    {
        private readonly IEventLogRepository _eventLogs;

        public EventValidator(IEventLogRepository eventLogs)
        {
            _eventLogs = eventLogs;

            RuleFor(x => x.EventDescription).NotEmpty().WithMessage("Az eventleírása kötelező.");

            RuleFor(x => x.EventTime).NotNull().WithMessage("Kötelező megadni!").MustAsync(async (eventObj, _, cancellation) =>
            {
                if (eventObj.EventLogid is null)
                    return false;

                var eventLog = await _eventLogs.GetByIdAsync(eventObj.EventLogid.Value);
                if (eventLog == null)
                    return false;

                return EventLogValidatorService.IsEventTimeInWindow(eventObj.EventTime, eventLog.MatchTime);

            }).WithMessage("Az event időpontja nem lehet a meccs kezdete előtt vagy az aktív státusz vége utáni időben.");
        }
    }
}
