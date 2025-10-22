using System;
using System.Security.Cryptography;
using System.Text;

namespace DesktopApp.Utils;

public static class HashHelper
{
    public static string ComputeHash(string input)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
        return BitConverter.ToString(bytes).Replace("-", "").ToLowerInvariant();
    }
}
