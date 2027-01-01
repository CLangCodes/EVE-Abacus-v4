using Application.Abstractions.Messaging;

namespace Application.Users.Manage.TwoFactorAuthentication.EnableTwoFactorAuthentication;

public sealed record EnableTwoFactorAuthenticationCommand(
    Guid UserId,
    string Code) : ICommand<EnableTwoFactorAuthenticationResponse>;
