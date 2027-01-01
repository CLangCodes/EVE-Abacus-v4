using Application.Abstractions.Messaging;

namespace Application.Users.Manage.TwoFactorAuthentication.DisableTwoFactorAuthentication;

public sealed record DisableTwoFactorAuthenticationCommand(
    Guid UserId,
    string Code) : ICommand<DisableTwoFactorAuthenticationResponse>;
