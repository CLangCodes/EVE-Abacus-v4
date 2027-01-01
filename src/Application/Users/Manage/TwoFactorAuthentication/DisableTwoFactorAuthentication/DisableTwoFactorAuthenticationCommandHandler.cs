using Application.Abstractions.Authentication;
using Application.Abstractions.Messaging;
using Application.Users.Registration.SendConfirmationEmail;
using Domain.Users;
using SharedKernel;

namespace Application.Users.Manage.TwoFactorAuthentication.DisableTwoFactorAuthentication;

/// <summary>
/// Enrollment in TwoFactorAuthentication with the current code from the Authenticator app
/// </summary>
/// <param name="userService"></param>
internal sealed class DisableTwoFactorAuthenticationCommandHandler
    (IUserService userService)
: ICommandHandler<
    DisableTwoFactorAuthenticationCommand,
    DisableTwoFactorAuthenticationResponse>
{
    public async Task<Result<DisableTwoFactorAuthenticationResponse>> Handle(
        DisableTwoFactorAuthenticationCommand command,
        CancellationToken cancellationToken)
    {
        Result result = await userService.DisableTwoFactorAuthentication(
            command.UserId,
            cancellationToken);

        if (result.IsFailure)
            return Result.Failure<DisableTwoFactorAuthenticationResponse>(
                UserErrors.PasswordResetFailed);

        return Result.Success(new DisableTwoFactorAuthenticationResponse());
    }
}
