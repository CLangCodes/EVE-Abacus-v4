using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Users;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Users.Login.LoginWithPassword;

internal sealed class LoginWithPasswordCommandHandler(
    IUserService userService) : ICommandHandler<LoginWithPasswordCommand, LoginWithPasswordResponse>
{
    public async Task<Result<LoginWithPasswordResponse>> Handle(
        LoginWithPasswordCommand command, 
        CancellationToken cancellationToken) =>
        await userService.LogUserInWithPassword(
            command.Email, 
            command.Password, 
            rememberMe: false,
            null);
}
