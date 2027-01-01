using Application.Abstractions.Authentication;
using Application.Abstractions.Messaging;
using Application.Users.Registration.SendConfirmationEmail;
using Domain.Users;
using SharedKernel;

namespace Application.Users.Manage.Password.ResetPassword;

internal sealed class ResetPasswordCommandHandler
    (IUserService userService)
: ICommandHandler<
    ResetPasswordCommand,
    ResetPasswordResponse>
{
    public async Task<Result<ResetPasswordResponse>> Handle(
        ResetPasswordCommand command,
        CancellationToken cancellationToken)
    {
        Result result = await userService.ResetPassword(
            command.Email,
            command.Password,
            command.ConfirmPassword,
            command.Code,
            cancellationToken);

        if (result.IsFailure)
            return Result.Failure<ResetPasswordResponse>(
                UserErrors.PasswordResetFailed);

        return Result.Success(new ResetPasswordResponse());
    }
}
