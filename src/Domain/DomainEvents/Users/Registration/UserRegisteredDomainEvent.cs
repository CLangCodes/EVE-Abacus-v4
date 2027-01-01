using SharedKernel;

namespace Domain.DomainEvents.Users.Registration;

public sealed record UserRegisteredDomainEvent(
    Guid UserId,
    string Email,
    Uri ReturnUrl,
    DateTime Timestamp
    ) : IDomainEvent;
