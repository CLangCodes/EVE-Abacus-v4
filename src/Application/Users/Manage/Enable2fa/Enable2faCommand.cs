using Application.Abstractions.Messaging;

namespace Application.Users.Manage.Enable2fa;

public sealed record Enable2faCommand(
    Guid UserId,
    string Code) : ICommand<Enable2faResponse>;
