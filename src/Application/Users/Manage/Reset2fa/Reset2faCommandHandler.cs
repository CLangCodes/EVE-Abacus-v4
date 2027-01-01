using Application.Abstractions.Authentication;
using Application.Abstractions.Messaging;
using Application.Users.Registration.SendConfirmationEmail;
using Domain.Users;
using SharedKernel;

namespace Application.Users.Manage.Reset2fa;

/// <summary>
/// Enrollment in 2fa with the current code from the Authenticator app
/// </summary>
/// <param name="userService"></param>
internal sealed class Reset2faCommandHandler
    (IUserService userService)
: ICommandHandler<
    Reset2faCommand,
    Reset2faResponse>
{
    public async Task<Result<Reset2faResponse>> Handle(
        Reset2faCommand command,
        CancellationToken cancellationToken)
    {
        Result<AuthenticatorKey> result = await userService.Get2faSharedKey(
            command.UserId,
            cancellationToken);

        if (result.IsFailure)
            return Result.Failure<Reset2faResponse>(
                UserErrors.PasswordResetFailed);

        return Result.Success(new Reset2faResponse(result.Value));
    }
}
