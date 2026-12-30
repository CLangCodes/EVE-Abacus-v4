using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Users;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Users.Login;

internal sealed class LoginUserCommandHandler(
    IUserService userService) : ICommandHandler<LoginUserCommand, LoginUserResponse>
{
    public async Task<Result<LoginUserResponse>> Handle(
        LoginUserCommand command, 
        CancellationToken cancellationToken) =>
        await userService.LogUserInWithPassword(
            command.Email, 
            command.Password, 
            rememberMe: false,
            null);
}
