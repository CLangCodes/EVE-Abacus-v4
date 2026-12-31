using SharedKernel;

namespace Domain.Users;

public sealed record UserChangedPasswordDomainEvent(
    Guid UserId,
    DateTime TimeStamp
    ) : IDomainEvent;
