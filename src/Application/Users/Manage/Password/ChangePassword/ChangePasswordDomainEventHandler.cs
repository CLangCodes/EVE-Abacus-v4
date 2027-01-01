using Application.Abstractions.Authentication;
using Domain.DomainEvents.Users.Manage.Password;
using Microsoft.Extensions.Logging;
using SharedKernel;

namespace Application.Users.Manage.Password.ChangePassword;

internal sealed class ChangePasswordDomainEventHandler
    : IDomainEventHandler<UserChangedPasswordDomainEvent>
{
    public Task Handle(
        UserChangedPasswordDomainEvent domainEvent,
        CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
