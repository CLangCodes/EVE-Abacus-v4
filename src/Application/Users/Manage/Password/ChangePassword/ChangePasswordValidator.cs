using FluentValidation;

namespace Application.Users.Manage.Password.ChangePassword;

internal sealed class ChangePasswordValidator
 : AbstractValidator<ChangePasswordCommand>
{
    public ChangePasswordValidator()
    {
        RuleFor(c => c.CurrentPassword)
            .NotEmpty()
            .MinimumLength(6)
            .MaximumLength(100);

        RuleFor(c => c.NewPassword)
            .NotEmpty()
            .MinimumLength(6)
            .MaximumLength(100);

        RuleFor(c => c.ConfirmPassword)
            .NotEmpty()
            .Equal(c => c.NewPassword);
    }
}
