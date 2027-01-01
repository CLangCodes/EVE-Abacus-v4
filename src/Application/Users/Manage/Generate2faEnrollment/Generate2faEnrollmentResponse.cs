using Domain.Users;

namespace Application.Users.Manage.Generate2faEnrollment;

public sealed record Generate2faEnrollmentResponse(AuthenticatorKey SharedKey);
