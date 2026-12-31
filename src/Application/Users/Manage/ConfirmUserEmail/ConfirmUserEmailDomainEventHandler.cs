using Application.Abstractions.Authentication;
using Domain.Users;
using Microsoft.Extensions.Logging;
using SharedKernel;

namespace Application.Users.Manage.ConfirmUserEmail;

internal sealed class ConfirmUserEmailDomainEventHandler
    : IDomainEventHandler<UserConfirmedEmailDomainEvent>
{
    public Task Handle(
        UserConfirmedEmailDomainEvent domainEvent,
        CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
