using FluentValidation;

namespace Application.Users.Manage.ForgotPassword;

internal sealed class ForgotPasswordValidator
 : AbstractValidator<ForgotPasswordCommand>
{
    public ForgotPasswordValidator()
    {
        RuleFor(c => c.Email)
            .NotEmpty()
            .EmailAddress();
    }
}
