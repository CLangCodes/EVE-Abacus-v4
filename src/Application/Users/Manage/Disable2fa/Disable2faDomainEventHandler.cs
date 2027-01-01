using Application.Abstractions.Authentication;
using Domain.Users;
using Microsoft.Extensions.Logging;
using SharedKernel;

namespace Application.Users.Manage.Disable2fa;

internal sealed class Disable2faDomainEventHandler
    : IDomainEventHandler<UserDisabled2faDomainEvent>
{
    public Task Handle(
        UserDisabled2faDomainEvent domainEvent,
        CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
