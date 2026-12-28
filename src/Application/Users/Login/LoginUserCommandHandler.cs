using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Users;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Users.Login;

internal sealed class LoginUserCommandHandler(
    IUserService userService) : ICommandHandler<LoginUserCommand>
{
    public async Task<Result> Handle(LoginUserCommand command, CancellationToken cancellationToken) =>
        await userService.LogUserInWithPassword(
            command.Email, 
            command.Password, 
            rememberMe: false);
}
