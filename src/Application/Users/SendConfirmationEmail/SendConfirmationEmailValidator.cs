using Application.Users.SendConfirmationEmail;
using FluentValidation;

namespace Application.Users.SendConfirmationEmail;

internal sealed class SendConfirmationEmailValidator
 : AbstractValidator<SendConfirmationEmailCommand>
{
    public SendConfirmationEmailValidator()
    {
        RuleFor(c => c.Email)
            .NotEmpty()
            .EmailAddress();
    }
}
