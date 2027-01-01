using Application.Abstractions.Authentication;
using Domain.Users;
using Microsoft.Extensions.Logging;
using SharedKernel;

namespace Application.Users.Manage.TwoFactorAuthentication.EnableTwoFactorAuthentication;

internal sealed class EnableTwoFactorAuthenticationDomainEventHandler
    : IDomainEventHandler<UserEnabledTwoFactorAuthenticationDomainEvent>
{
    public Task Handle(
        UserEnabledTwoFactorAuthenticationDomainEvent domainEvent,
        CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
