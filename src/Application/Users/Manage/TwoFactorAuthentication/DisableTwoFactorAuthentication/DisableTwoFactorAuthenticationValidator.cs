using FluentValidation;

namespace Application.Users.Manage.TwoFactorAuthentication.DisableTwoFactorAuthentication;

internal sealed class DisableTwoFactorAuthenticationValidator
 : AbstractValidator<DisableTwoFactorAuthenticationCommand>
{
    public DisableTwoFactorAuthenticationValidator()
    {
        
    }
}
