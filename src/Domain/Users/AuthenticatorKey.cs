using System.Text;

namespace Domain.Users;

/// <summary>
/// A data object for the Authentication Key through the MS Identities TwoFactorAuthentication
/// </summary>
public sealed class AuthenticatorKey
{
    private readonly string _key;
    private readonly Uri _uri;

    private AuthenticatorKey(string key, Uri uri)
    {
        _key = key;
        _uri = uri;
    }

    public static AuthenticatorKey Create(string key, Uri uri)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ArgumentNullException.ThrowIfNull(uri);

        return new AuthenticatorKey(key, uri);
    }

    public string FormattedKey => FormatKey(_key);

    /// <summary>
    /// QR code should be handled securely
    /// </summary>
    public string QrCodeUri => _uri.AbsoluteUri;

    private static string FormatKey(string unformattedKey)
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

        return result.ToString().ToLowerInvariant();
    }
}
