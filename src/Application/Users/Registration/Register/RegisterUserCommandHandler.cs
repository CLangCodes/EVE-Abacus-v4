using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Users;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Users.Registration.Register;

internal sealed class RegisterUserCommandHandler(IUserService userService)
    : ICommandHandler<RegisterUserCommand, RegisterUserResponse>
{
    public async Task<Result<RegisterUserResponse>> Handle(RegisterUserCommand command, CancellationToken cancellationToken)
    {
        Result<RegisterUserResponse> result = await userService.RegisterAsync(
            command.Email,
            command.Password,
            command.ReturnUrl,
            cancellationToken);

        if (!result.IsSuccess)
        {
            return Result.Failure<RegisterUserResponse>(result.Error);
        }

        return Result.Success(new RegisterUserResponse(result.Value.Id, result.Value.RedirectUri));
    }
}
