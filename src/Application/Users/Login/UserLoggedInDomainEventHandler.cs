using System;
using System.Collections.Generic;
using System.Text;
using Domain.Users;
using SharedKernel;

namespace Application.Users.Login;

internal class UserLoggedInDomainEventHandler : IDomainEventHandler<UserLoggedInDomainEvent>
{
    public Task Handle(UserLoggedInDomainEvent domainEvent, CancellationToken cancellationToken)
    {
        // TODO: Send an email verification link, etc.
        return Task.CompletedTask;
    }
}
