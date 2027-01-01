using Application.Abstractions.Authentication;
using Application.Abstractions.Messaging;
using Application.Users.Registration.SendConfirmationEmail;
using Domain.Users;
using SharedKernel;

namespace Application.Users.Manage.Generate2faEnrollment;

/// <summary>
/// Enrollment in 2fa with the current code from the Authenticator app
/// </summary>
/// <param name="userService"></param>
internal sealed class Generate2faEnrollmentCommandHandler
    (IUserService userService)
: ICommandHandler<
    Generate2faEnrollmentCommand,
    Generate2faEnrollmentResponse>
{
    public async Task<Result<Generate2faEnrollmentResponse>> Handle(
        Generate2faEnrollmentCommand command,
        CancellationToken cancellationToken)
    {
        Result<AuthenticatorKey> result = await userService.Get2faSharedKey(
            command.UserId,
            cancellationToken);

        if (result.IsFailure)
            return Result.Failure<Generate2faEnrollmentResponse>(
                UserErrors.PasswordResetFailed);

        return Result.Success(new Generate2faEnrollmentResponse(result.Value));
    }
}
