using Application.Abstractions.Authentication;
using Application.Abstractions.Messaging;
using Application.Users.Registration.SendConfirmationEmail;
using Domain.Users;
using SharedKernel;

namespace Application.Users.Manage.Disable2fa;

/// <summary>
/// Enrollment in 2fa with the current code from the Authenticator app
/// </summary>
/// <param name="userService"></param>
internal sealed class Disable2faCommandHandler
    (IUserService userService)
: ICommandHandler<
    Disable2faCommand,
    Disable2faResponse>
{
    public async Task<Result<Disable2faResponse>> Handle(
        Disable2faCommand command,
        CancellationToken cancellationToken)
    {
        Result result = await userService.Disable2fa(
            command.UserId,
            cancellationToken);

        if (result.IsFailure)
            return Result.Failure<Disable2faResponse>(
                UserErrors.PasswordResetFailed);

        return Result.Success(new Disable2faResponse());
    }
}
