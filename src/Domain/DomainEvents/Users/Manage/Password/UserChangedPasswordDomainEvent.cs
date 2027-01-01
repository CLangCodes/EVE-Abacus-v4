using SharedKernel;

namespace Domain.DomainEvents.Users.Manage.Password;

public sealed record UserChangedPasswordDomainEvent(
    Guid UserId,
    DateTime TimeStamp
    ) : IDomainEvent;
