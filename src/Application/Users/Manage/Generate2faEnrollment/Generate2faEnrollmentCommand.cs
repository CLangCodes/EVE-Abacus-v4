using Application.Abstractions.Messaging;

namespace Application.Users.Manage.Generate2faEnrollment;

public sealed record Generate2faEnrollmentCommand(
    Guid UserId,
    string Code) : ICommand<Generate2faEnrollmentResponse>;
