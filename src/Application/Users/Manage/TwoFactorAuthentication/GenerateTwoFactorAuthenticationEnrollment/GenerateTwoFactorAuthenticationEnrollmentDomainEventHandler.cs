using Application.Abstractions.Authentication;
using Domain.DomainEvents.Users.Manage.TwoFactorAuthentication;
using Microsoft.Extensions.Logging;
using SharedKernel;

namespace Application.Users.Manage.TwoFactorAuthentication.GenerateTwoFactorAuthenticationEnrollment;

internal sealed class GenerateTwoFactorAuthenticationEnrollmentDomainEventHandler
    : IDomainEventHandler<UserGeneratedTwoFactorAuthenticationRequestDomainEvent>
{
    public Task Handle(
        UserGeneratedTwoFactorAuthenticationRequestDomainEvent domainEvent,
        CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
