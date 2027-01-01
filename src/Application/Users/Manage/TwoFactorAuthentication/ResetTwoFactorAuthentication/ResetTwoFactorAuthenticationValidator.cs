using FluentValidation;

namespace Application.Users.Manage.TwoFactorAuthentication.ResetTwoFactorAuthentication;

internal sealed class ResetTwoFactorAuthenticationValidator
 : AbstractValidator<ResetTwoFactorAuthenticationCommand>
{
    public ResetTwoFactorAuthenticationValidator()
    {
        RuleFor(c => c.UserId)
            .NotEmpty();
    }
}
