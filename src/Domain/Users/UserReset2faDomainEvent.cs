using SharedKernel;

namespace Domain.Users;

public sealed record UserResetTwoFactorAuthenticationDomainEvent(
    Guid UserId,
    DateTime Timestamp
    ) : IDomainEvent;
