using FluentValidation;

namespace Application.Users.Registration.SendConfirmationEmail;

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
