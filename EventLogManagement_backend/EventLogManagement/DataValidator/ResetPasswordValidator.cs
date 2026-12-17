using EventLogManagement.DTO;
using FluentValidation;

namespace EventLogManagement.DataValidator
{
    public class ResetPasswordValidator : AbstractValidator<ResetPasswordDto>
    {
        public ResetPasswordValidator()
        {
            RuleFor(x => x.token).NotEmpty().WithMessage("A token nem lehet üres.");
            RuleFor(x => x.newPassword).NotEmpty().WithMessage("A jelszó nem lehet üres.")
                .MinimumLength(8).WithMessage("A jelszónak legalább 8 karakter hosszúnak kell lennie.");
        }
    }
}
