using Application.Abstractions.Authentication;
using Application.Abstractions.Messaging;
using Domain.Users;
using SharedKernel;

namespace Application.Users.Registration.SendConfirmationEmail;

internal sealed class SendConfirmationEmailCommandHandler
    (IUserService userService)
: ICommandHandler<
    SendConfirmationEmailCommand,
    SendConfirmationEmailResponse>
{
    public async Task<Result<SendConfirmationEmailResponse>> Handle(
        SendConfirmationEmailCommand command, 
        CancellationToken cancellationToken)
    {
        Result<Uri> result = await userService.SendConfirmationEmail(
            command.UserId, 
            command.Email, 
            command.ReturnUrl, 
            cancellationToken);

        if (result.IsFailure)
            return Result.Failure<SendConfirmationEmailResponse>(UserErrors.ConfirmationEmailNotSent);
        return Result.Success(new SendConfirmationEmailResponse(result.Value));
    }
}
