using Application.Abstractions.Authentication;
using Domain.DomainEvents.Users.Registration;
using Microsoft.Extensions.Logging;
using SharedKernel;

namespace Application.Users.Registration.Register;

internal sealed class UserRegisteredDomainEventHandler : IDomainEventHandler<UserRegisteredDomainEvent>
{
    public Task Handle(
        UserRegisteredDomainEvent domainEvent, 
        //ILogger<UserRegisteredDomainEventHandler> logger,
        CancellationToken cancellationToken)
    {
        //userService.SendConfirmationEmail(
        //    domainEvent.UserId.ToString(),
        //    domainEvent.Email,
        //    domainEvent.ReturnUrl,
        //    cancellationToken);

        //logger.LogInformation("User registered with ID: {UserId}, Email: {Email}, ReturnUrl: {ReturnUrl}",
        //    domainEvent.UserId,
        //    domainEvent.Email,
        //    domainEvent.ReturnUrl);

        // TODO: Send an email verification link, etc.
        return Task.CompletedTask;
    }
}
