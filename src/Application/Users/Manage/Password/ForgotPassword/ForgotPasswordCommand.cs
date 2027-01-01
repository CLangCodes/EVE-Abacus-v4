using Application.Abstractions.Messaging;

namespace Application.Users.Manage.Password.ForgotPassword;

public sealed record ForgotPasswordCommand(
    string Email
    ) : ICommand<ForgotPasswordResponse>;
