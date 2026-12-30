using System;
using System.Collections.Generic;
using System.Text;
using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Application.Users.GetByEmail;
using Domain.Users;
using SharedKernel;

namespace Application.Users.ConfirmUserEmail;

internal sealed class ConfirmUserEmailCommandHandler(IUserService userService)
    : ICommandHandler<ConfirmUserEmailCommand, Result>
{
    public async Task<Result> Handle(ConfirmUserEmailCommand command, CancellationToken cancellationToken)
    {
        if (command.UserId is null || command.Code is null)
        {
            return Result.Failure(UserErrors.InvalidEmailConfirmationCode);
        }

        Result<User> user = await userService.GetByIdAsync(
            Guid.TryParse(command.UserId, out Guid userId)
                ? userId : Guid.Empty, 
            cancellationToken);

        if (user.IsFailure)
        {
            return Result.Failure(UserErrors.InvalidEmailConfirmationCode);
        }

        Result confirmResult = await userService.ConfirmEmail(
            command.UserId, 
            command.Code);

    }
}
