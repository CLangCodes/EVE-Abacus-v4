using Application.Abstractions.Messaging;

namespace Application.Users.ResetPassword;

public sealed record ResetPasswordCommand(
    string Email,
    string Password,
    string ConfirmPassword,
    string Code
    ) : ICommand<ResetPasswordResponse>;
