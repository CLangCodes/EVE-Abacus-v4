using System;
using System.Collections.Generic;
using System.Text;
using Application.Users.Register;
using FluentValidation;

namespace Application.Users.Login.LoginWithPassword;

internal class LoginWithPasswordCommandValidator : AbstractValidator<LoginWithPasswordCommand>
{
    public LoginWithPasswordCommandValidator()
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
