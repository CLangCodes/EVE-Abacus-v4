using SharedKernel;

namespace Domain.Users;

public sealed record UserConfirmedEmailDomainEvent(
    string UserId,
    DateTime TimeStamp) : IDomainEvent;
