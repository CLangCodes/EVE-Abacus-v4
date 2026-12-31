using System;
using System.Collections.Generic;
using System.Text;
using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Application.Users.Get.GetByEmail;
using Domain.Users;
using SharedKernel;

namespace Application.Users.Registration.ConfirmUserEmail;

internal sealed class ConfirmUserEmailCommandHandler(IUserService userService)
    : ICommandHandler<ConfirmUserEmailCommand, ConfirmUserEmailResponse>
{
    public async Task<Result<ConfirmUserEmailResponse>> Handle(ConfirmUserEmailCommand command, CancellationToken cancellationToken)
    {
        if (command.UserId is null || command.Code is null)
        {
            return Result.Failure<ConfirmUserEmailResponse>(UserErrors.InvalidEmailConfirmationCode);
        }

        Result<User> user = await userService.GetByIdAsync(
            Guid.TryParse(command.UserId, out Guid userId)
                ? userId : Guid.Empty, 
            cancellationToken);

        if (user.IsFailure)
        {
            return Result.Failure<ConfirmUserEmailResponse>(UserErrors.InvalidEmailConfirmationCode);
        }

        Result confirmResult = await userService.ConfirmEmail(
            command.UserId, 
            command.Code);

        if (confirmResult.IsFailure)
        {
            return Result.Failure<ConfirmUserEmailResponse>(UserErrors.InvalidEmailConfirmationCode);
        }

        return new ConfirmUserEmailResponse();
    }
}
