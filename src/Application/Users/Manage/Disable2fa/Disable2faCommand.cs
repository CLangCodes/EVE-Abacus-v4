using Application.Abstractions.Messaging;

namespace Application.Users.Manage.Disable2fa;

public sealed record Disable2faCommand(
    Guid UserId,
    string Code) : ICommand<Disable2faResponse>;
