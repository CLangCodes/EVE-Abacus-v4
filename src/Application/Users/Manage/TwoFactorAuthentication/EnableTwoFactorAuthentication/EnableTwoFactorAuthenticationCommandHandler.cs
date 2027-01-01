using Application.Abstractions.Authentication;
using Application.Abstractions.Messaging;
using Application.Users.Registration.SendConfirmationEmail;
using Domain.Users;
using SharedKernel;

namespace Application.Users.Manage.TwoFactorAuthentication.EnableTwoFactorAuthentication;

/// <summary>
/// Enrollment in TwoFactorAuthentication with the current code from the Authenticator app
/// </summary>
/// <param name="userService"></param>
internal sealed class EnableTwoFactorAuthenticationCommandHandler
    (IUserService userService)
: ICommandHandler<
    EnableTwoFactorAuthenticationCommand,
    EnableTwoFactorAuthenticationResponse>
{
    public async Task<Result<EnableTwoFactorAuthenticationResponse>> Handle(
        EnableTwoFactorAuthenticationCommand command,
        CancellationToken cancellationToken)
    {
        Result<IEnumerable<string>?> result = await userService.EnableTwoFactorAuthentication(
            command.UserId,
            command.Code,
            cancellationToken);

        if (result.IsFailure)
            return Result.Failure<EnableTwoFactorAuthenticationResponse>(
                UserErrors.PasswordResetFailed);

        return Result.Success(new EnableTwoFactorAuthenticationResponse(result.Value));
    }
}
