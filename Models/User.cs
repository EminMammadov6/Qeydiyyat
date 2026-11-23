using System.Security.Cryptography;

namespace RegistrationApp.Models;

public sealed class User : Person
{
    private readonly byte[] _passwordSalt;
    private readonly byte[] _passwordHash;

    // Kənardakı kod new User(...) ilə yoxlamanı keçə bilməz.
    private User(string name, string email, string password, string address, string gender)
        : base(name, email, address, gender)
    {
        _passwordSalt = RandomNumberGenerator.GetBytes(16);
        _passwordHash = Rfc2898DeriveBytes.Pbkdf2(
            password, _passwordSalt, 600_000, HashAlgorithmName.SHA256, 32);
    }

    public override string GetDisplayName()
    {
        return Name;
    }

    public static bool TryCreate(
        string name, string email, string password, string address, string gender,
        out User user, out string error)
    {
        user = null;
        error = ValidateName(name) ?? ValidateEmail(email) ?? ValidatePassword(password)
            ?? ValidateAddress(address) ?? ValidateGender(gender);
        if (error is not null)
        {
            return false;
        }

        user = new User(name.Trim(), email.Trim(), password, address.Trim(), gender.Trim());
        error = string.Empty;
        return true;
    }

    internal static string ValidateName(string name) =>
        string.IsNullOrWhiteSpace(name) ? "Ad boş ola bilməz." : null;

    internal static string ValidateEmail(string email) =>
        email == null || !HasValidEmailFormat(email.Trim())
            ? "Düzgün e-poçt ünvanı daxil et. Ünvan yalnız bir @ işarəsi içərməlidir." : null;

    internal static string ValidatePassword(string password) =>
        password == null || password.Count(char.IsDigit) < 8 ||
        !password.Any(char.IsUpper) ||
        !password.Any(character => char.IsPunctuation(character) || char.IsSymbol(character))
            ? "Parolda ən azı 8 rəqəm, 1 böyük hərf və 1 xüsusi simvol (məsələn, ., !, @) olmalıdır." : null;

    internal static string ValidateAddress(string address) =>
        string.IsNullOrWhiteSpace(address) ? "Ünvan boş ola bilməz." : null;

    internal static string ValidateGender(string gender)
    {
        string value = gender?.Trim().Replace('İ', 'i').Replace('I', 'ı').ToLowerInvariant();
        return value is "kişi" or "kisi" or "qadın" or "qadin"
            ? null
            : "Düzgün cins daxil et (kişi və ya qadın).";
    }

    private static bool HasValidEmailFormat(string email)
    {
        int atPosition = -1;
        int lastDomainDot = -1;

        for (int index = 0; index < email.Length; index++)
        {
            char character = email[index];
            if (char.IsWhiteSpace(character) || char.IsControl(character))
            {
                return false;
            }

            if (character == '@')
            {
                if (index == 0 || atPosition != -1)
                {
                    return false;
                }

                atPosition = index;
            }
            else if (atPosition != -1)
            {
                if (character == '.')
                {
                    if (index == atPosition + 1 || index == lastDomainDot + 1)
                    {
                        return false;
                    }

                    lastDomainDot = index;
                }
                else if (!(char.IsAsciiLetterOrDigit(character) || character == '-'))
                {
                    return false;
                }
            }
            else if (!(char.IsAsciiLetterOrDigit(character) || character is '.' or '_' or '-' or '+'))
            {
                return false;
            }
        }

        return atPosition != -1 && lastDomainDot != -1 && lastDomainDot < email.Length - 1;
    }
}
