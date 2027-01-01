using FluentValidation;

namespace Application.Users.Manage.Password.SendResetPasswordEmail;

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
