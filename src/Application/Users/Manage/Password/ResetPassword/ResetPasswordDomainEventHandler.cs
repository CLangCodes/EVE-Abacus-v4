using Application.Abstractions.Authentication;
using Domain.DomainEvents.Users.Manage.Password;
using Microsoft.Extensions.Logging;
using SharedKernel;

namespace Application.Users.Manage.Password.ResetPassword;

internal sealed class ResetPasswordDomainEventHandler
    : IDomainEventHandler<PasswordWasResetDomainEvent>
{
    public Task Handle(
        PasswordWasResetDomainEvent domainEvent,
        CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
