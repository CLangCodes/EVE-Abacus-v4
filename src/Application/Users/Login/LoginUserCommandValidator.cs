using System;
using System.Collections.Generic;
using System.Text;
using Application.Users.Register;
using FluentValidation;

namespace Application.Users.Login;

internal class LoginUserCommandValidator : AbstractValidator<LoginUserCommand>
{
    public LoginUserCommandValidator()
    {
        RuleFor(c => c.Email)
            .NotEmpty()
            .EmailAddress();
        RuleFor(c => c.Password)
            .NotEmpty()
            .MinimumLength(8)
            .MaximumLength(256);
    }
}
