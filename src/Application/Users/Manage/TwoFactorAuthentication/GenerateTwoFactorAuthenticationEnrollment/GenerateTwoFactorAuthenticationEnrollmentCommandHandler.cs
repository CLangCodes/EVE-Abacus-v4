using Application.Abstractions.Authentication;
using Application.Abstractions.Messaging;
using Application.Users.Registration.SendConfirmationEmail;
using Domain.Users;
using SharedKernel;

namespace Application.Users.Manage.TwoFactorAuthentication.GenerateTwoFactorAuthenticationEnrollment;

/// <summary>
/// Enrollment in TwoFactorAuthentication with the current code from the Authenticator app
/// </summary>
/// <param name="userService"></param>
internal sealed class GenerateTwoFactorAuthenticationEnrollmentCommandHandler
    (IUserService userService)
: ICommandHandler<
    GenerateTwoFactorAuthenticationEnrollmentCommand,
    GenerateTwoFactorAuthenticationEnrollmentResponse>
{
    public async Task<Result<GenerateTwoFactorAuthenticationEnrollmentResponse>> Handle(
        GenerateTwoFactorAuthenticationEnrollmentCommand command,
        CancellationToken cancellationToken)
    {
        Result<AuthenticatorKey> result = await userService.GetTwoFactorAuthenticationSharedKey(
            command.UserId,
            cancellationToken);

        if (result.IsFailure)
            return Result.Failure<GenerateTwoFactorAuthenticationEnrollmentResponse>(
                UserErrors.PasswordResetFailed);

        return Result.Success(new GenerateTwoFactorAuthenticationEnrollmentResponse(result.Value));
    }
}
