using Application.Abstractions.Authentication;
using Application.Abstractions.Messaging;
using Domain.Users;
using SharedKernel;

namespace Application.Users.Manage.Password.SendResetPasswordEmail;

internal sealed class SendResetPasswordEmailCommandHandler
    (IUserService userService)
: ICommandHandler<
    SendResetPasswordEmailCommand,
    SendResetPasswordEmailResponse>
{
    public async Task<Result<SendResetPasswordEmailResponse>> Handle(
        SendResetPasswordEmailCommand command, 
        CancellationToken cancellationToken)
    {
        Result<Uri> result = await userService.SendResetPasswordEmail(
            command.Email, 
            cancellationToken);

        if (result.IsFailure)
            return Result.Failure<SendResetPasswordEmailResponse>(
                UserErrors.ConfirmationEmailNotSent);

        return Result.Success(
            new SendResetPasswordEmailResponse(
                result.Value));
    }
}
