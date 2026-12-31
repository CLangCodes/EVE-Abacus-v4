using Application.Abstractions.Messaging;

namespace Application.Users.Manage.ForgotPassword;

public sealed record ForgotPasswordCommand(
    string Email
    ) : ICommand<ForgotPasswordResponse>;
