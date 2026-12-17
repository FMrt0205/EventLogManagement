using EventLogManagement.DTO;
using FluentValidation;

namespace EventLogManagement.DataValidator
{
    public class ForgotPasswordValidator : AbstractValidator<ForgotPasswordDto>
    {
        public ForgotPasswordValidator()
        {
            RuleFor(x => x.email).NotEmpty().WithMessage("Az e-mail cím nem lehet üres.")
                .EmailAddress().WithMessage("Az e-mail cím formátuma nem megfelelő.");
        }
    }
}
