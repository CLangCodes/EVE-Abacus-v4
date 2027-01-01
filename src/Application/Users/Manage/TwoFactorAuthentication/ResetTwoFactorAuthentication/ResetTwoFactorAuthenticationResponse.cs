using Domain.Users;

namespace Application.Users.Manage.TwoFactorAuthentication.ResetTwoFactorAuthentication;

public sealed record ResetTwoFactorAuthenticationResponse(AuthenticatorKey SharedKey);
