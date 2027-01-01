using FluentValidation;

namespace Application.Users.Manage.TwoFactorAuthentication.GenerateTwoFactorAuthenticationEnrollment;

internal sealed class GenerateTwoFactorAuthenticationEnrollmentValidator
 : AbstractValidator<GenerateTwoFactorAuthenticationEnrollmentCommand>
{
    public GenerateTwoFactorAuthenticationEnrollmentValidator()
    {
        RuleFor(c => c.UserId)
            .NotEmpty();
    }
}
