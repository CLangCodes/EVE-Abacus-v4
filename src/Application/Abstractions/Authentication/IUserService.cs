using System;
using System.Collections.Generic;
using System.Text;
using Application.Users.Login.LoginWithPassword;
using Application.Users.Registration.Register;
using Domain.Users;
using SharedKernel;

namespace Application.Abstractions.Authentication;

public interface IUserService
{
    Task<Result<LoginWithPasswordResponse>> LogUserInWithPassword(
        string email, 
        string password, 
        bool rememberMe,
        Uri? returnUrl);

    Task<Result<RegisterUserResponse>> RegisterAsync(
        string email, 
        string password, 
        Uri returnUrl,
        CancellationToken cancellationToken);

    Task<Result<User>> GetByIdAsync(
        Guid id, 
        CancellationToken cancellationToken);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="email"></param>
    /// <param name="returnUrl"></param>
    /// <param name="cancellationToken"></param>
    /// <returns> The redirect Uri. </returns>
    Task<Result<Uri>> SendConfirmationEmail(
        string userId,
        string email,
        Uri returnUrl,
        CancellationToken cancellationToken);

    Task<Result> ConfirmEmail(
        string userId,
        string code);

    Task<Result<Uri>> SendResetPasswordEmail(
        string email,
        CancellationToken cancellationToken);

    Task<Result> ResetPassword(
        string email,
        string password,
        string confirmPassword,
        string code,
        CancellationToken cancellationToken);

    Task<Result<Uri>> ForgotPassword(
        string email,
        CancellationToken cancellationToken);

    Task<Result> ChangePassword(
        string email,
        string CurrentPassword,
        string NewPassword,
        string ConfirmPassword,
        CancellationToken cancellationToken);

    Task<Result<AuthenticatorKey>> GetTwoFactorAuthenticationSharedKey(
        Guid userId,
        CancellationToken cancellationToken);

    Task<Result<IEnumerable<string>?>> EnableTwoFactorAuthentication(
        Guid userId,
        string code,
        CancellationToken cancellationToken);

    Task<Result> ResetTwoFactorAuthentication(
        Guid userId,
        CancellationToken cancellationToken);

    Task<Result> DisableTwoFactorAuthentication(
    Guid userId,
    CancellationToken cancellationToken);
}
