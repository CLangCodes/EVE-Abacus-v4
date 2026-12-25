using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Users;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Users.Register;

internal sealed class RegisterUserCommandHandler(IApplicationDbContext context)
    : ICommandHandler<RegisterUserCommand, Guid>
{
    public async Task<Result<Guid>> Handle(RegisterUserCommand command, CancellationToken cancellationToken)
    {
        if (await context.EAUsers.AnyAsync(u => u.Email == command.Email, cancellationToken))
        {
            return Result.Failure<Guid>(UserErrors.EmailNotUnique);
        }

        var user = new User
        (
            Guid.NewGuid(),
            command.Email,
            command.FirstName,
            command.LastName
        );

        user.Raise(new UserRegisteredDomainEvent(user.Id));

        context.EAUsers.Add(user);

        await context.SaveChangesAsync(cancellationToken);

        return user.Id;
    }
}
