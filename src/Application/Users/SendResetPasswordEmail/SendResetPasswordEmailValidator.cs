using Application.Users.SendResetPasswordEmail;
using FluentValidation;

namespace Application.Users.SendResetPasswordEmail;

internal sealed class SendResetPasswordEmailValidator
 : AbstractValidator<SendResetPasswordEmailCommand>
{
    public SendResetPasswordEmailValidator()
    {
        RuleFor(c => c.Email)
            .NotEmpty()
            .EmailAddress();
    }
}
