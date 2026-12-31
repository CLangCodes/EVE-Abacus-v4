using Application.Abstractions.Authentication;
using Domain.Users;
using Microsoft.Extensions.Logging;
using SharedKernel;

namespace Application.Users.Manage.Enable2fa;

internal sealed class Enable2faDomainEventHandler
    : IDomainEventHandler<UserEnabled2faDomainEvent>
{
    public Task Handle(
        UserEnabled2faDomainEvent domainEvent,
        CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
