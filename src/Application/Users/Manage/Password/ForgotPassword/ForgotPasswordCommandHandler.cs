using Application.Abstractions.Authentication;
using Application.Abstractions.Messaging;
using Application.Users.Registration.SendConfirmationEmail;
using Domain.Users;
using SharedKernel;

namespace Application.Users.Manage.Password.ForgotPassword;

internal sealed class ForgotPasswordCommandHandler
    (IUserService userService)
: ICommandHandler<
    ForgotPasswordCommand,
    ForgotPasswordResponse>
{
    public async Task<Result<ForgotPasswordResponse>> Handle(
        ForgotPasswordCommand command,
        CancellationToken cancellationToken)
    {
        Result<Uri> result = await userService.ForgotPassword(
            command.Email,
            cancellationToken);

        if (result.IsFailure)
            return Result.Failure<ForgotPasswordResponse>(
                UserErrors.PasswordResetFailed);

        return Result.Success(new ForgotPasswordResponse(result.Value));
    }
}
