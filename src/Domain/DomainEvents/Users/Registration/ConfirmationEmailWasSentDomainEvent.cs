using SharedKernel;

namespace Domain.DomainEvents.Users.Registration;

public sealed record ConfirmationEmailWasSentDomainEvent(
    Guid UserId,
    string Email,
    DateTime Timestamp
    ) : IDomainEvent;
