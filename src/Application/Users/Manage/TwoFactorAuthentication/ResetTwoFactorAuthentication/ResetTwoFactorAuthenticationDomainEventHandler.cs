using Application.Abstractions.Authentication;
using Domain.Users;
using Microsoft.Extensions.Logging;
using SharedKernel;

namespace Application.Users.Manage.TwoFactorAuthentication.ResetTwoFactorAuthentication;

internal sealed class ResetTwoFactorAuthenticationDomainEventHandler
    : IDomainEventHandler<UserResetTwoFactorAuthenticationDomainEvent>
{
    public Task Handle(
        UserResetTwoFactorAuthenticationDomainEvent domainEvent,
        CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
