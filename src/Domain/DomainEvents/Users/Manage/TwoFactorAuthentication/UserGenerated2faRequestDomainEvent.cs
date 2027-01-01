using SharedKernel;

namespace Domain.DomainEvents.Users.Manage.TwoFactorAuthentication;

public sealed record UserGeneratedTwoFactorAuthenticationRequestDomainEvent(
    Guid UserId,
    DateTime Timestamp
    ) : IDomainEvent;
