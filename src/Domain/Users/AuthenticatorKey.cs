using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Users;

internal class AuthenticatorKey
{
    public string Key { get; set; }

    internal string FormatKeyToLower(string unformattedKey)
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

        // For the identities platform
#pragma warning disable CA1308 // Normalize strings to uppercase
        return result.ToString().ToLowerInvariant();
#pragma warning restore CA1308 // Normalize strings to uppercase
    }
}
