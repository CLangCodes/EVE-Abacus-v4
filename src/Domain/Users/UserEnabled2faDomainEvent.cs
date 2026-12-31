using SharedKernel;

namespace Domain.Users;

public sealed record UserEnabled2faDomainEvent(
    Guid UserId,
    DateTime Timestamp) : IDomainEvent;
