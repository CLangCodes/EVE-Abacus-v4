using Application.Abstractions.Messaging;

namespace Application.Users.Manage.TwoFactorAuthentication.ResetTwoFactorAuthentication;

public sealed record ResetTwoFactorAuthenticationCommand(
    Guid UserId,
    string Code) : ICommand<ResetTwoFactorAuthenticationResponse>;
