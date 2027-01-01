using SharedKernel;

namespace Domain.DomainEvents.Users.Registration;

public sealed record UserConfirmedEmailDomainEvent(
    Guid UserId,
    DateTime TimeStamp) : IDomainEvent;
