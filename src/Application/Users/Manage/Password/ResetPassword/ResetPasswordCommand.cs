using Application.Abstractions.Messaging;

namespace Application.Users.Manage.Password.ResetPassword;

public sealed record ResetPasswordCommand(
    string Email,
    string Password,
    string ConfirmPassword,
    string Code
    ) : ICommand<ResetPasswordResponse>;
