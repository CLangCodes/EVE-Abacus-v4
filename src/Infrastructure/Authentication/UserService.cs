
using System.Buffers.Text;
using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;
using Application.Abstractions.Authentication;
using Application.Users.Login.LoginWithPassword;
using Application.Users.Registration.Register;
using Domain.DomainEvents.Users.Login;
using Domain.DomainEvents.Users.Manage.Password;
using Domain.DomainEvents.Users.Manage.TwoFactorAuthentication;
using Domain.DomainEvents.Users.Registration;
using Domain.Users;
using Infrastructure.Authorization;
using Infrastructure.DomainEvents;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SharedKernel;

namespace Infrastructure.Authentication;

public class UserService(
    IDateTimeProvider dateTimeProvider,
    IDomainEventsDispatcher domainEventsDispatcher,
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    IUserStore<ApplicationUser> userStore,
    IEmailSender<ApplicationUser> emailSender,
    RoleManager<ApplicationRole> roleManager,
    IOptions<BaseUrlOptions> baseUrl,
    IServiceScopeFactory serviceScopeFactory,
    UrlEncoder urlEncoder
    ) : IUserService
{

    public Task<Result<User>> GetByIdAsync(
        Guid id, 
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public async Task<Result<RegisterUserResponse>> RegisterAsync(
        string email,
        string password,
        Uri returnUrl,
        CancellationToken cancellationToken)
    {
        ApplicationUser newUser;
        IUserEmailStore<ApplicationUser> emailStore = GetEmailStore();

        try
        {
            newUser = ApplicationUser.CreateUser();
        } catch
        {
            throw new InvalidOperationException($"Can't create an instance of '{nameof(ApplicationUser)}'. " +
                $"Ensure that '{nameof(ApplicationUser)}' is not an abstract class and has a parameterless constructor.");
        }

        await userStore.SetUserNameAsync(newUser, email, cancellationToken);

        await emailStore.SetEmailAsync(newUser, email, CancellationToken.None);

        IdentityResult result = await userManager.CreateAsync(newUser, password);

        if (!result.Succeeded)
        {
            return Result.Failure<RegisterUserResponse>(UserErrors.RegistrationFailed);
        }

        Result<Uri> confirmationResult = await SendConfirmationEmail(
            newUser.Id.ToString(),
            newUser.Email!,
            returnUrl,
            cancellationToken);

        Result roleAssignmentResult = await AssignUserToRole(newUser, RoleType.User);

        if (!roleAssignmentResult.IsSuccess)
        {
            return Result.Failure<RegisterUserResponse>(roleAssignmentResult.Error);
        }

        return Result.Success(new RegisterUserResponse(newUser.Id, confirmationResult.Value));
    }

    private IUserEmailStore<ApplicationUser> GetEmailStore()
    {
        if (!userManager.SupportsUserEmail)
        {
            throw new NotSupportedException("The default UI requires a user store with email support.");
        }
        return (IUserEmailStore<ApplicationUser>)userStore;
    }

    public async Task<Result<Uri>> SendConfirmationEmail(
        string userId, 
        string email, 
        Uri returnUrl,
        CancellationToken cancellationToken)
    {
        ApplicationUser? user = await userManager.FindByEmailAsync(email);

        if (user is null)
            return (Result<Uri>)Result.Failure(UserErrors.NotFoundByEmail); 

        string code = await userManager.GenerateEmailConfirmationTokenAsync(user);
        code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
        BaseUrlOptions baseUrlValue = baseUrl.Value;
        var uriBuilder = new UriBuilder(baseUrlValue.BaseUrl)
        {
            Path = "Account/ConfirmEmail",
            Query = $"userId={Uri.EscapeDataString(user.Id.ToString())}" +
                $"&code={Uri.EscapeDataString(code)}" +
                $"&returnUrl={Uri.EscapeDataString(returnUrl.OriginalString)}"
        };

        string callbackUrl = uriBuilder.Uri.ToString();

        await emailSender.SendConfirmationLinkAsync(user, email, HtmlEncoder.Default.Encode(callbackUrl));

        List<ConfirmationEmailWasSentDomainEvent> domainEvents = [ 
            new(
                user.Id,
                user.Email ?? string.Empty,
                dateTimeProvider.UtcNow)];

        await domainEventsDispatcher.DispatchAsync(
            domainEvents, 
            CancellationToken.None);

        return Result<Uri>.Success(uriBuilder.Uri);
    }

    private async Task<Result> AssignUserToRole(
        ApplicationUser user,
        string role)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            return Result.Failure(UserErrors.RoleNotFound);
        }
        await userManager.AddToRoleAsync(user, role);
        return Result.Success();
    }

    public async Task<Result<LoginWithPasswordResponse>> LogUserInWithPassword(
        string email, 
        string password, 
        bool rememberMe,
        Uri? returnUrl)
    {
        string? normalizedEmail = userManager.NormalizeEmail(email);

        ApplicationUser? user = await userManager.FindByEmailAsync(normalizedEmail);

        if (user is null)
            return Result.Failure<LoginWithPasswordResponse>(UserErrors.SignInFailed);
        
        SignInResult check = await signInManager.CheckPasswordSignInAsync(
            user, 
            password, 
            lockoutOnFailure: false);

        if (check.IsLockedOut)
            return Result.Failure<LoginWithPasswordResponse>(UserErrors.LockedOut);

        if (!check.Succeeded)
            return Result.Failure<LoginWithPasswordResponse>(UserErrors.SignInFailed);

        List<UserLoggedInDomainEvent> domainEvent = [new UserLoggedInDomainEvent(
            user.Id,
            user.Email!,
            returnUrl ?? baseUrl.Value.BaseUrl,
            dateTimeProvider.UtcNow)];
        
        await domainEventsDispatcher.DispatchAsync(domainEvent);

        return Result.Success(new LoginWithPasswordResponse());
    }

    public async Task<Result> ConfirmEmail(string userId, string code)
    {
        ApplicationUser? user = await userManager.FindByIdAsync(userId);

        if (user is null)
            return Result.Failure<LoginWithPasswordResponse>(UserErrors.InvalidEmailConfirmationCode);

        string decryptedCode = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));

        IdentityResult result = await userManager.ConfirmEmailAsync(user, decryptedCode);
        if (!result.Succeeded)
        {
            return Result.Failure<LoginWithPasswordResponse>(UserErrors.InvalidEmailConfirmationCode);
        }
        List<UserConfirmedEmailDomainEvent> domainEvents = [
            new(
                user.Id,
                dateTimeProvider.UtcNow
            )
        ];
        await domainEventsDispatcher.DispatchAsync(domainEvents);
        return Result.Success();
    }

    public async Task<Result> ResetPassword(
        string email,
        string password,
        string confirmPassword,
        string code,
        CancellationToken cancellationToken)
    {
        ApplicationUser? user = await userManager.FindByEmailAsync(email);

        if (user is null)
            return Result.Success(); // Don't reveal that the user does not exist

        IdentityResult result = await userManager.ResetPasswordAsync(user, code, password);

        if (result.Succeeded)
        {
            List<PasswordWasResetDomainEvent> domainEvents = [
                new(
                    user.Id,
                    dateTimeProvider.UtcNow
                )
            ];
            await domainEventsDispatcher.DispatchAsync(domainEvents, CancellationToken.None);
            return Result.Success();
        }
        else
        {
            return Result.Failure(UserErrors.PasswordResetFailed);
        }
    }

    public async Task<Result<Uri>> SendResetPasswordEmail(string email, CancellationToken cancellationToken)
    {
        using IServiceScope scope = serviceScopeFactory.CreateScope();
        NavigationManager navigationManger = scope.ServiceProvider.GetRequiredService<NavigationManager>();

        ApplicationUser? user = await userManager.FindByEmailAsync(email);

        if (user is null)
            return Result.Success<Uri>(new Uri("Account/ForgotPasswordConfirmation")); // Don't reveal that the user does not exist
        
        string code = await userManager.GeneratePasswordResetTokenAsync(user);
        code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
        var callbackUrl = new Uri(navigationManger.GetUriWithQueryParameters(
            navigationManger.ToAbsoluteUri("Account/ResetPassword").AbsoluteUri,
            new Dictionary<string, object?> { ["code"] = code }));

        return Result.Success<Uri>(callbackUrl);

    }

    public async Task<Result<Uri>> ForgotPassword(string email, CancellationToken cancellationToken)
    {
        using IServiceScope scope = serviceScopeFactory.CreateScope();
        NavigationManager navigationManger = scope.ServiceProvider.GetRequiredService<NavigationManager>();

        var redirectUrl = new Uri("Account/ForgotPasswordConfirmation");

        ApplicationUser? user = await userManager.FindByEmailAsync(email);

        if (user is null)
            return Result.Success<Uri>(redirectUrl); // Don't reveal that the user does not exist

        string code = await userManager.GeneratePasswordResetTokenAsync(user);
        code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
        string callbackUrl = navigationManger.GetUriWithQueryParameters(
            navigationManger.ToAbsoluteUri("Account/ResetPassword").AbsoluteUri,
            new Dictionary<string, object?> { ["code"] = code });

        await emailSender.SendPasswordResetLinkAsync(user, email, HtmlEncoder.Default.Encode(callbackUrl));
        return Result.Success<Uri>(redirectUrl);
    }

    public async Task<Result> ChangePassword(
        string email, 
        string CurrentPassword, 
        string NewPassword, 
        string ConfirmPassword, 
        CancellationToken cancellationToken)
    {
        ApplicationUser? user = await userManager.FindByEmailAsync(email);

        if (user is null)
            return Result.Failure(UserErrors.NotFoundByEmail);

        IdentityResult result = await userManager.ChangePasswordAsync(user, CurrentPassword, NewPassword);

        if (!result.Succeeded)
            return Result.Failure(UserErrors.PasswordResetFailed);

        return Result.Success();
    }

    public async Task<Result<IEnumerable<string>?>> EnableTwoFactorAuthentication(
        Guid userId,
        string code,
        CancellationToken cancellationToken)
    {
        ApplicationUser? user = await userManager.FindByIdAsync(userId.ToString());

        if (user is null)
            return Result.Failure<IEnumerable<string>?>(UserErrors.NotFoundById);

        string verificationCode = code.Replace(" ", string.Empty).Replace("-", string.Empty);

        bool isTwoFactorAuthenticationTokenValid = await userManager.VerifyTwoFactorTokenAsync(
            user, 
            userManager.Options.Tokens.AuthenticatorTokenProvider, 
            verificationCode);

        if (!isTwoFactorAuthenticationTokenValid)
            return Result.Failure<IEnumerable<string>?>(UserErrors.InvalidTwoFactorAuthenticationCode);

        await userManager.SetTwoFactorEnabledAsync(user, true);

        int recoveryCodeCount = await userManager.CountRecoveryCodesAsync(user);
        IEnumerable<string>? recoveryCodes = null;
        if (recoveryCodeCount == 0)
            recoveryCodes = await userManager.GenerateNewTwoFactorRecoveryCodesAsync(user, 10);

        List<UserEnabledTwoFactorAuthenticationDomainEvent> domainEvents = [ new UserEnabledTwoFactorAuthenticationDomainEvent(
            userId,
            dateTimeProvider.UtcNow)];

        await domainEventsDispatcher.DispatchAsync(domainEvents, CancellationToken.None);

        return Result.Success(recoveryCodes);
    }

    public async Task<Result> DisableTwoFactorAuthentication(Guid userId, CancellationToken cancellationToken)
    {
        ApplicationUser? user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            return Result.Failure(UserErrors.NotFoundById);

        await userManager.SetTwoFactorEnabledAsync(user, false);

        List<UserDisabledTwoFactorAuthenticationDomainEvent> domainEvents = [ new UserDisabledTwoFactorAuthenticationDomainEvent(
            userId,
            dateTimeProvider.UtcNow)];
        await domainEventsDispatcher.DispatchAsync(domainEvents, CancellationToken.None);

        return Result.Success();
    }


    public async Task<Result<AuthenticatorKey>> GetTwoFactorAuthenticationSharedKey(
        Guid userId, 
        CancellationToken cancellationToken)
    {
        ApplicationUser? user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            return Result.Failure<AuthenticatorKey>(UserErrors.NotFoundById);

        string? unformattedKey = await userManager.GetAuthenticatorKeyAsync(user);
        if (string.IsNullOrEmpty(unformattedKey))
        {
            await userManager.ResetAuthenticatorKeyAsync(user);
            unformattedKey = await userManager.GetAuthenticatorKeyAsync(user);
        }

        if (string.IsNullOrEmpty(unformattedKey))
        {
            return Result.Failure<AuthenticatorKey>(UserErrors.InvalidTwoFactorAuthenticationAuthKey);
        }

        string sharedKey = FormatKey(unformattedKey);
        string email = await userManager.GetEmailAsync(user);

        if (string.IsNullOrEmpty(email))
        {
            return Result.Failure<AuthenticatorKey>(UserErrors.NotFoundByEmail);
        }

        var authenticatorUri = new Uri(GenerateQrCodeUri(email, unformattedKey));

        return Result.Success(AuthenticatorKey.Create(sharedKey, authenticatorUri));
    }

    private string FormatKey(string unformattedKey)
    {
        var result = new StringBuilder();
        int currentPosition = 0;
        while (currentPosition + 4 < unformattedKey.Length)
        {
            result.Append(unformattedKey.AsSpan(currentPosition, 4)).Append(' ');
            currentPosition += 4;
        }
        if (currentPosition < unformattedKey.Length)
        {
            result.Append(unformattedKey.AsSpan(currentPosition));
        }

#pragma warning disable CA1308 // Normalize strings to uppercase
        return result.ToString().ToLowerInvariant();
#pragma warning restore CA1308 // Normalize strings to uppercase
    }

    private string GenerateQrCodeUri(string email, string unformattedKey)
    {
        return string.Format(
            CultureInfo.InvariantCulture,
            "otpauth://totp/{0}:{1}?secret={2}&issuer={0}&digits=6",
            urlEncoder.Encode("Microsoft.AspNetCore.Identity.UI"),
            urlEncoder.Encode(email),
            unformattedKey);
    }

    public async Task<Result> ResetTwoFactorAuthentication(Guid userId, CancellationToken cancellationToken)
    {
        ApplicationUser? user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            return Result.Failure(UserErrors.NotFoundById);

        await userManager.SetTwoFactorEnabledAsync(user, false);
        
        await userManager.ResetAuthenticatorKeyAsync(user);

        List<UserResetTwoFactorAuthenticationDomainEvent> domainEvents = [ new UserResetTwoFactorAuthenticationDomainEvent(
            userId,
            dateTimeProvider.UtcNow)];
        await domainEventsDispatcher.DispatchAsync(domainEvents, CancellationToken.None);

        return Result.Success();
    }
}
