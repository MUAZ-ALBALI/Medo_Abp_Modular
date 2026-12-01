using System;
using System.Linq;
using Volo.Abp;

namespace BaseModule.Helpers;

public class PasswordExtension
{
    public static string RandomPassword()
    {
        var random = new Random();
        var password = new string([.. Enumerable.Repeat("0123456789", 3).Select(s => s[random.Next(s.Length)])]);
        password += new string([.. Enumerable.Repeat("ABCDEFGHIJCLMNOPQRSTUVWXYZ", 1).Select(s => s[random.Next(s.Length)])]);
        password += new string([.. Enumerable.Repeat("abcdefghijclmnopqrstuvwxyz", 1).Select(s => s[random.Next(s.Length)])]);
        password += new string([.. Enumerable.Repeat("!@#$%*", 1).Select(s => s[random.Next(s.Length)])]);

        return new string([.. RandomHelper.GenerateRandomizedList(password)]);
    }
}
