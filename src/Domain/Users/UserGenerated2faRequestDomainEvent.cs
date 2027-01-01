using SharedKernel;

namespace Domain.Users;

public sealed record UserGenerated2faRequestDomainEvent(
    Guid UserId,
    DateTime Timestamp
    ) : IDomainEvent;
