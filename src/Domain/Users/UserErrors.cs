using SharedKernel;

namespace Domain.Users;

public static class UserErrors
{
    public static Error NotFound(Guid userId) => Error.NotFound(
        "Users.NotFound",
        $"The user with the Id = '{userId}' was not found");

    public static Error Unauthorized() => Error.Failure(
        "Users.Unauthorized",
        "You are not authorized to perform this action.");

    public static readonly Error NotFoundByEmail = Error.NotFound(
        "Users.NotFoundByEmail",
        "The user with the specified email was not found");

    public static readonly Error NotFoundById = Error.NotFound(
        "Users.NotFoundById",
        "The user with the specified Id was not found");

    public static readonly Error EmailNotUnique = Error.Conflict(
        "Users.EmailNotUnique",
        "The provided email is not unique");
    public static readonly Error RoleNotFound = Error.NotFound(
        "Users.RoleNotFound",
        "The specified role was not found");

    public static readonly Error RegistrationFailed = Error.NotFound(
        "Users.RegistrationFailed",
        "The user registration failed.");

    public static readonly Error SignInFailed = Error.Unauthorized(
        "Users.SignInFailed",
        "The user name or password was incorrect. Log in failed.");

    public static readonly Error LockedOut = Error.Unauthorized(
        "Users.LockedOut",
        "Account is temporarily locked. Try again later.");

    public static readonly Error ConfirmationEmailNotSent = Error.Failure(
        "Users.ConfirmationEmailNotSent",
        "Failed to send confirmation email.");

    public static readonly Error InvalidEmailConfirmationCode = Error.Unauthorized(
        "Users.InvalidEmailConfirmationCode",
        "The provided email confirmation code is invalid.");

    public static readonly Error InvalidTwoFactorAuthenticationCode = Error.Unauthorized(
        "Users.InvalidTwoFactorAuthenticationCode",
        "The provided Verification code is invalid.");

    public static readonly Error InvalidTwoFactorAuthenticationAuthKey = Error.Unauthorized(
        "Users.InvalidTwoFactorAuthenticationAuthKey",
        "The provided 2 Factor Authentication key is invalid.");

    public static readonly Error PasswordResetFailed = Error.Failure(
        "Users.PasswordResetFailed",
        "Failed to reset the user's password.");
}
