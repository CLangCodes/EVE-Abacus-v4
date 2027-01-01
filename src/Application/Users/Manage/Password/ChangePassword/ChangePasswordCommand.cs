using Application.Abstractions.Messaging;

namespace Application.Users.Manage.Password.ChangePassword;

public sealed record ChangePasswordCommand(
    string Email,
    string CurrentPassword,
    string NewPassword,
    string ConfirmPassword
    ) : ICommand<ChangePasswordResponse>;
