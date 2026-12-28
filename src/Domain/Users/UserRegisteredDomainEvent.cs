using SharedKernel;

namespace Domain.Users;

public sealed record UserRegisteredDomainEvent(
    Guid UserId,
    string Email,
    Uri ReturnUrl,
    DateTime Timestamp
    ) : IDomainEvent;
