using Application.Abstractions.Authentication;
using Domain.Users;
using Microsoft.Extensions.Logging;
using SharedKernel;

namespace Application.Users.SendConfirmationEmail;

internal sealed class SendConfirmationEmailDomainEventHandler
    : IDomainEventHandler<ConfirmationEmailWasSentDomainEvent>
{
    public Task Handle(
        ConfirmationEmailWasSentDomainEvent domainEvent, 
        CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
