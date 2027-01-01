using Application.Abstractions.Authentication;
using Domain.Users;
using Microsoft.Extensions.Logging;
using SharedKernel;

namespace Application.Users.Manage.Reset2fa;

internal sealed class Reset2faDomainEventHandler
    : IDomainEventHandler<UserReset2faDomainEvent>
{
    public Task Handle(
        UserReset2faDomainEvent domainEvent,
        CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
