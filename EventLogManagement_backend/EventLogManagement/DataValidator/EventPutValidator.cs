using EventLogManagement.Services;
using EventLogManagement.DTO;
using EventLogManagement.Models;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace EventLogManagement.DataValidator
{
    public class EventPutValidator : AbstractValidator<UpdateEventDto>
    {
        private readonly NeondbContext _context;
        public EventPutValidator(NeondbContext context) 
        {
            _context = context;


            RuleFor(x => x.EventDescription).NotEmpty().WithMessage("Az eventleírása kötelező.");

            RuleFor(x => x.EventTime).NotNull().WithMessage("Kötelező megadni!").MustAsync(async (eventObj, _, cancellation) =>
            {
                var eventLog = await _context.EventLogs.FindAsync(eventObj.EventLogid);

                if (eventLog == null)
                    return false;
                else
                {

                    return eventObj.EventTime.HasValue &&
                    EventLogValidatorService.IsEventTimeInWindow(eventObj.EventTime.Value, eventLog.MatchTime);
                }


            }).WithMessage("Az event időpontja nem lehet a meccs kezdete előtt vagy az aktív státusz vége utáni időben.");
        }
    }
}
