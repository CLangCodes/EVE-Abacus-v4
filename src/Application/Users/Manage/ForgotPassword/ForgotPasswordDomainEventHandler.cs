using Application.Abstractions.Authentication;
using Domain.Users;
using Microsoft.Extensions.Logging;
using SharedKernel;

namespace Application.Users.Manage.ForgotPassword;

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
