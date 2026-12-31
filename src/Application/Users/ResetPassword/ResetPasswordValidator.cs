using Application.Users.ResetPassword;
using Application.Users.SendConfirmationEmail;
using FluentValidation;

namespace Application.Users.ResetPassword;

internal sealed class ResetPasswordValidator
 : AbstractValidator<ResetPasswordCommand>
{
    public ResetPasswordValidator()
    {
        RuleFor(c => c.Email)
            .NotEmpty()
            .EmailAddress();
        RuleFor(c => c.Password)
            .NotEmpty()
            .MinimumLength(6)
            .MaximumLength(100);
        RuleFor(c => c.ConfirmPassword)
            .Equal(c => c.Password);
        RuleFor(c => c.Code)
            .NotEmpty();
    }
}
