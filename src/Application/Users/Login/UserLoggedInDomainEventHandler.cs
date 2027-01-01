using System;
using System.Collections.Generic;
using System.Text;
using Domain.DomainEvents.Users.Login;
using Microsoft.Extensions.Logging;
using SharedKernel;

namespace Application.Users.Login;

internal class UserLoggedInDomainEventHandler(ILogger<UserLoggedInDomainEventHandler> logger) : IDomainEventHandler<UserLoggedInDomainEvent>
{
    public Task Handle(
        UserLoggedInDomainEvent domainEvent, 
        CancellationToken cancellationToken)
    {
        // TODO: Send an email verification link, etc.
        logger.LogInformation("{UserId} has logged in at {Time}", 
            domainEvent.UserId, 
            domainEvent.TimeStamp);
        return Task.CompletedTask;
    }
}
