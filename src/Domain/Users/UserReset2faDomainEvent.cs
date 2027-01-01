using SharedKernel;

namespace Domain.Users;

public sealed record UserReset2faDomainEvent(
    Guid UserId,
    DateTime Timestamp
    ) : IDomainEvent;
