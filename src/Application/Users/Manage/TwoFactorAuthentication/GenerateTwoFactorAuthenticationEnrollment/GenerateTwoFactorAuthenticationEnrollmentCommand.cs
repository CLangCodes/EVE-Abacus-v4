using Application.Abstractions.Messaging;

namespace Application.Users.Manage.TwoFactorAuthentication.GenerateTwoFactorAuthenticationEnrollment;

public sealed record GenerateTwoFactorAuthenticationEnrollmentCommand(
    Guid UserId,
    string Code) : ICommand<GenerateTwoFactorAuthenticationEnrollmentResponse>;
