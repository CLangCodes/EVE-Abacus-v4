using FluentValidation;

namespace Application.Users.Manage.Reset2fa;

internal sealed class Reset2faValidator
 : AbstractValidator<Reset2faCommand>
{
    public Reset2faValidator()
    {
        RuleFor(c => c.UserId)
            .NotEmpty();
    }
}
