using SharedKernel;

namespace Domain.DomainEvents.Users.Manage.TwoFactorAuthentication;

public sealed record UserEnabledTwoFactorAuthenticationDomainEvent(
    Guid UserId,
    DateTime Timestamp) : IDomainEvent;
