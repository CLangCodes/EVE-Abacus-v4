using SharedKernel;

namespace Domain.Users;

public sealed record UserLoggedInDomainEvent(
    Guid UserId,
    string Email,
    Uri ReturnUrl,
    DateTime TimeStamp
    ) : IDomainEvent;
