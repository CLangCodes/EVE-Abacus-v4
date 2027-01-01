using SharedKernel;

namespace Domain.DomainEvents.Users.Manage.TwoFactorAuthentication;

public sealed record UserResetTwoFactorAuthenticationDomainEvent(
    Guid UserId,
    DateTime Timestamp
    ) : IDomainEvent;
