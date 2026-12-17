using EventLogManagement.DTO;
using FluentValidation;

namespace EventLogManagement.DataValidator
{
    public class UpdateUserValidator : AbstractValidator<UpdateUserDto>
    {
        public UpdateUserValidator()
        {
            RuleFor(x => x.email).NotEmpty().WithMessage("Az e-mail cím nem lehet üres.")
                .EmailAddress().WithMessage("Az e-mail cím formátuma nem megfelelő.");
            RuleFor(x => x.first_name).NotEmpty().WithMessage("A keresztnév nem lehet üres.");
            RuleFor(x => x.last_name).NotEmpty().WithMessage("A vezetéknév nem lehet üres.");
            RuleFor(x => x.phone_number).NotEmpty().WithMessage("A telefonszám nem lehet üres.")
                .Length(11, 11).WithMessage("A telefonszámnak pontosan 11 karakter hosszúnak kell lennie.")
                .Matches(@"^\d+$").WithMessage("A telefonszám csak numerikus karaktert tartalmazhat.");
            RuleFor(x => x.roleid).Must(r => r == 1 || r == 2)
                .WithMessage("A szerepkör csak 1 (Admin) vagy 2 (User) lehet.");
            RuleFor(x => x.password).MinimumLength(8).When(x => !string.IsNullOrEmpty(x.password))
                .WithMessage("A jelszónak legalább 8 karakter hosszúnak kell lennie.");
        }
    }
}
