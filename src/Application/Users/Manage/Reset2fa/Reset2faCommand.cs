using Application.Abstractions.Messaging;

namespace Application.Users.Manage.Reset2fa;

public sealed record Reset2faCommand(
    Guid UserId,
    string Code) : ICommand<Reset2faResponse>;
