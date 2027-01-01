using SharedKernel;

namespace Domain.DomainEvents.Users.Login;

public sealed record UserLoggedInDomainEvent(
    Guid UserId,
    string Email,
    Uri ReturnUrl,
    DateTime TimeStamp
    ) : IDomainEvent;
