using SharedKernel;

namespace Domain.Users;

public sealed record UserGeneratedTwoFactorAuthenticationRequestDomainEvent(
    Guid UserId,
    DateTime Timestamp
    ) : IDomainEvent;
