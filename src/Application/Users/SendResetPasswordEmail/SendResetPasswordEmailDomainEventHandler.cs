using Application.Abstractions.Authentication;
using Domain.Users;
using Microsoft.Extensions.Logging;
using SharedKernel;

namespace Application.Users.SendResetPasswordEmail;

internal sealed class SendResetPasswordEmailDomainEventHandler
    : IDomainEventHandler<ConfirmationEmailWasSentDomainEvent>
{
    public Task Handle(
        ConfirmationEmailWasSentDomainEvent domainEvent, 
        CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
