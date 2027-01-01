using Application.Abstractions.Authentication;
using Application.Abstractions.Messaging;
using Application.Users.Registration.SendConfirmationEmail;
using Domain.Users;
using SharedKernel;

namespace Application.Users.Manage.Enable2fa;

/// <summary>
/// Enrollment in 2fa with the current code from the Authenticator app
/// </summary>
/// <param name="userService"></param>
internal sealed class Enable2faCommandHandler
    (IUserService userService)
: ICommandHandler<
    Enable2faCommand,
    Enable2faResponse>
{
    public async Task<Result<Enable2faResponse>> Handle(
        Enable2faCommand command,
        CancellationToken cancellationToken)
    {
        Result<IEnumerable<string>?> result = await userService.Enable2fa(
            command.UserId,
            command.Code,
            cancellationToken);

        if (result.IsFailure)
            return Result.Failure<Enable2faResponse>(
                UserErrors.PasswordResetFailed);

        return Result.Success(new Enable2faResponse(result.Value));
    }
}
