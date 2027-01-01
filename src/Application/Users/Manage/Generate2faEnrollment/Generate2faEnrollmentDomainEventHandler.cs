using Application.Abstractions.Authentication;
using Domain.Users;
using Microsoft.Extensions.Logging;
using SharedKernel;

namespace Application.Users.Manage.Generate2faEnrollment;

internal sealed class Generate2faEnrollmentDomainEventHandler
    : IDomainEventHandler<UserGenerated2faRequestDomainEvent>
{
    public Task Handle(
        UserGenerated2faRequestDomainEvent domainEvent,
        CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
