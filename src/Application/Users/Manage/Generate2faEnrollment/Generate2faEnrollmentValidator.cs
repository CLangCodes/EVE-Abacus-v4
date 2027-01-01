using FluentValidation;

namespace Application.Users.Manage.Generate2faEnrollment;

internal sealed class Generate2faEnrollmentValidator
 : AbstractValidator<Generate2faEnrollmentCommand>
{
    public Generate2faEnrollmentValidator()
    {
        RuleFor(c => c.UserId)
            .NotEmpty();
    }
}
