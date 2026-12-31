using FluentValidation;

namespace Application.Users.Manage.Enable2fa;

internal sealed class Enable2faValidator
 : AbstractValidator<Enable2faCommand>
{
    public Enable2faValidator()
    {
        RuleFor(c => c.Code)
            .NotEmpty()
            .MinimumLength(6);
    }
}
