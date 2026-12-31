using Application.Abstractions.Authentication;
using Domain.Users;
using Microsoft.Extensions.Logging;
using SharedKernel;

namespace Application.Users.Manage.ResetPassword;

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
