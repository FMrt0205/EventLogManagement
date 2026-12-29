using EventLogManagement.DTO;
using EventLogManagement.Repositories;
using EventLogManagement.Services;
using FluentValidation;

namespace EventLogManagement.DataValidator
{
    public class EventPutValidator : AbstractValidator<UpdateEventDto>
    {
        private readonly IEventLogRepository _eventLogs;

        public EventPutValidator(IEventLogRepository eventLogs)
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

                return eventObj.EventTime.HasValue &&
                       EventLogValidatorService.IsEventTimeInWindow(eventObj.EventTime.Value, eventLog.MatchTime);

            }).WithMessage("Az event időpontja nem lehet a meccs kezdete előtt vagy az aktív státusz vége utáni időben.");
        }
    }
}
