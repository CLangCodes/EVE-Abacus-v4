using SharedKernel;

namespace Domain.Users;

public sealed record UserConfirmedEmailDomainEvent(
    Guid UserId,
    DateTime TimeStamp) : IDomainEvent;
