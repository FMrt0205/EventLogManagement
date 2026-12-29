using EventLogManagement.Models;
using FluentValidation;
using EventLogManagement.DTO;

namespace EventLogManagement.DataValidator
{
    public class EventLogValidator : AbstractValidator<CreateEventLogDto>

    {
        public EventLogValidator() 
        {
            RuleFor(x => x.CompetitionName).NotEmpty().WithMessage("A verseny neve nem lehet üres.");
            RuleFor(x => x.HomeTeam).NotEmpty().WithMessage("A hazai csapat neve nem lehet üres.");
            RuleFor(x => x.AwayTeam).NotEmpty().WithMessage("A vendég csapat neve nem lehet üres.");
            RuleFor(x => x.MatchTime).NotNull().WithMessage("A meccs időpontja nem lehet üres.")
                .GreaterThanOrEqualTo(DateTime.Now.Date).WithMessage("A meccs időpontja nem lehet a múltban.");
            RuleFor(x => x.SecurityOfficerContact).Length(11,11).WithMessage("A biztonsági tiszt kontaktja maximum 11 karakter lehet.")
                .Matches(@"^\d+$").WithMessage("A biztonsági tiszt kontaktja csak numerikus karaktert tartalmazhat.");
            RuleFor(x => x.EventLogOfficerContact).Length(11,11).WithMessage("Az eseménynapló tiszt kontaktja maximum 11 karakter lehet.")
                .Matches(@"^\d+$").WithMessage("Az eseménynapló tiszt kontaktja csak numerikus karaktert tartalmazhat.");
            RuleFor(x => x.PhoneNumber).NotEmpty().WithMessage("A telefonszám megadása kötelező.")
                .Length(11,11).WithMessage("A telefonszámnak pontosan 11 karakter hosszúnak kell lennie.")
                .Matches(@"^\d+$").WithMessage("A telefonszám csak numerikus karaktert tartalmazhat.");

        }

    }
}
