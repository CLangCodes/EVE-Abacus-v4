using FluentValidation;

namespace Application.Users.Manage.TwoFactorAuthentication.EnableTwoFactorAuthentication;

internal sealed class EnableTwoFactorAuthenticationValidator
 : AbstractValidator<EnableTwoFactorAuthenticationCommand>
{
    public EnableTwoFactorAuthenticationValidator()
    {
        RuleFor(c => c.Code)
            .NotEmpty()
            .MinimumLength(6);
    }
}
