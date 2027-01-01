using Application.Abstractions.Authentication;
using Application.Abstractions.Messaging;
using Application.Users.Registration.SendConfirmationEmail;
using Domain.Users;
using SharedKernel;

namespace Application.Users.Manage.Password.ChangePassword;

internal sealed class ChangePasswordCommandHandler
    (IUserService userService)
: ICommandHandler<
    ChangePasswordCommand,
    ChangePasswordResponse>
{
    public async Task<Result<ChangePasswordResponse>> Handle(
        ChangePasswordCommand command,
        CancellationToken cancellationToken)
    {
        Result result = await userService.ChangePassword(
            command.Email,
            command.CurrentPassword,
            command.NewPassword,
            command.ConfirmPassword,
            cancellationToken);

        if (result.IsFailure)
            return Result.Failure<ChangePasswordResponse>(
                UserErrors.PasswordResetFailed);

        return Result.Success(new ChangePasswordResponse());
    }
}
