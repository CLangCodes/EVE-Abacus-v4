using Application.Abstractions.Authentication;
using Domain.DomainEvents.Users.Manage.Password;
using Microsoft.Extensions.Logging;
using SharedKernel;

namespace Application.Users.Manage.Password.ForgotPassword;

internal sealed class ForgotPasswordDomainEventHandler
    : IDomainEventHandler<UserForgotPasswordDomainEvent>
{
    public Task Handle(
        UserForgotPasswordDomainEvent domainEvent,
        CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
