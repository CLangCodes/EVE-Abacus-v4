using Application.Abstractions.Authentication;
using Domain.Users;
using Microsoft.Extensions.Logging;
using SharedKernel;

namespace Application.Users.Manage.TwoFactorAuthentication.DisableTwoFactorAuthentication;

internal sealed class DisableTwoFactorAuthenticationDomainEventHandler
    : IDomainEventHandler<UserDisabledTwoFactorAuthenticationDomainEvent>
{
    public Task Handle(
        UserDisabledTwoFactorAuthenticationDomainEvent domainEvent,
        CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
