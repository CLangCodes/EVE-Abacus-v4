using Application.Abstractions.Authentication;
using Application.Abstractions.Messaging;
using Application.Users.Registration.SendConfirmationEmail;
using Domain.Users;
using SharedKernel;

namespace Application.Users.Manage.TwoFactorAuthentication.ResetTwoFactorAuthentication;

/// <summary>
/// Enrollment in TwoFactorAuthentication with the current code from the Authenticator app
/// </summary>
/// <param name="userService"></param>
internal sealed class ResetTwoFactorAuthenticationCommandHandler
    (IUserService userService)
: ICommandHandler<
    ResetTwoFactorAuthenticationCommand,
    ResetTwoFactorAuthenticationResponse>
{
    public async Task<Result<ResetTwoFactorAuthenticationResponse>> Handle(
        ResetTwoFactorAuthenticationCommand command,
        CancellationToken cancellationToken)
    {
        Result<AuthenticatorKey> result = await userService.GetTwoFactorAuthenticationSharedKey(
            command.UserId,
            cancellationToken);

        if (result.IsFailure)
            return Result.Failure<ResetTwoFactorAuthenticationResponse>(
                UserErrors.PasswordResetFailed);

        return Result.Success(new ResetTwoFactorAuthenticationResponse(result.Value));
    }
}
