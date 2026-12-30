using SharedKernel;

namespace Domain.Users;

public sealed record ConfirmationEmailWasSentDomainEvent(
    Guid UserId,
    string Email,
    DateTime Timestamp
    ) : IDomainEvent;
