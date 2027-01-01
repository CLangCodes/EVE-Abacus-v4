using Domain.Users;

namespace Application.Users.Manage.Reset2fa;

public sealed record Reset2faResponse(AuthenticatorKey SharedKey);
