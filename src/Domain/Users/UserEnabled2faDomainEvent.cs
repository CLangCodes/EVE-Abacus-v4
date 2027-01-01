using SharedKernel;

namespace Domain.Users;

public sealed record UserEnabledTwoFactorAuthenticationDomainEvent(
    Guid UserId,
    DateTime Timestamp) : IDomainEvent;
