using System.Security.Cryptography;
using System.Text;

namespace Business.Utilities;

public static class PasswordHelper
{
    private const string Lowercase = "abcdefghijklmnopqrstuvwxyz";
    private const string Uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private const string Digits = "0123456789";
    // private const string Symbols = "!@#$%^&*()_+-=[]{}|;:,.<>?";
    // This string includes more symbols.
    private const string Symbols = "!\"#$%&'()*+,-./:;<=>?@[\\]^_`{|}~";


    /// <summary>
    /// Generates a cryptographically secure password with enforced complexity.
    /// Password will have at least one lowercase, one uppercase, one digit, and one symbol.
    /// Length must be between 12 and 128 characters.
    /// </summary>
    public static string GenerateRandomPassword(int length = 12)
    {
        if (length < 12 || length > 128)
            throw new ArgumentOutOfRangeException(nameof(length), "Password length must be between 12 and 128.");

        var randomChars = new StringBuilder(length);
        using var rng = RandomNumberGenerator.Create();

        // Ensure at least one character from each required set
        randomChars.Append(GetRandomChar(Lowercase, rng));
        randomChars.Append(GetRandomChar(Uppercase, rng));
        randomChars.Append(GetRandomChar(Digits, rng));
        randomChars.Append(GetRandomChar(Symbols, rng));

        // Fill remaining length with random characters from all sets
        string allChars = Lowercase + Uppercase + Digits + Symbols;
        for (int i = randomChars.Length; i < length; i++)
        {
            randomChars.Append(GetRandomChar(allChars, rng));
        }

        // Shuffle to avoid predictable order (first 4 guaranteed)
        return ShuffleString(randomChars.ToString(), rng);
    }

    private static char GetRandomChar(string charset, RandomNumberGenerator rng)
    {
        byte[] buffer = new byte[4];
        rng.GetBytes(buffer);
        uint num = BitConverter.ToUInt32(buffer, 0);
        return charset[(int)(num % (uint)charset.Length)];
    }

    private static string ShuffleString(string input, RandomNumberGenerator rng)
    {
        char[] array = input.ToCharArray();
        for (int i = array.Length - 1; i > 0; i--)
        {
            byte[] buffer = new byte[4];
            rng.GetBytes(buffer);
            uint num = BitConverter.ToUInt32(buffer, 0);
            int j = (int)(num % (uint)(i + 1));

            // Swap
            (array[i], array[j]) = (array[j], array[i]);
        }
        return new string(array);
    }
}
