namespace RegistrationApp.Models;

public sealed class User : Person
{
    // Kənardakı kod new User(...) ilə yoxlamanı keçə bilməz.
    private User(string name, string email, string address, string gender)
        : base(name, email, address, gender)
    {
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
        error = ValidateName(name);
        if (error is null)
        {
            error = ValidateEmail(email);
        }
        if (error is null)
        {
            error = ValidatePassword(password);
        }
        if (error is null)
        {
            error = ValidateAddress(address);
        }
        if (error is null)
        {
            error = ValidateGender(gender);
        }

        if (error is not null)
        {
            return false;
        }
        else
        {
            user = new User(name.Trim(), email.Trim(), address.Trim(), gender.Trim());
            error = string.Empty;
            return true;
        }
    }

    internal static string ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return "Ad boş ola bilməz.";
        }
        else
        {
            return null;
        }
    }

    internal static string ValidateEmail(string email)
    {
        if (email is null || !HasValidEmailFormat(email.Trim()))
        {
            return "Düzgün e-poçt ünvanı daxil et. Ünvan yalnız bir @ işarəsi içərməlidir.";
        }
        else
        {
            return null;
        }
    }

    internal static string ValidatePassword(string password)
    {
        const string error = "Parolda ən azı 8 rəqəm, 1 böyük hərf və 1 xüsusi simvol (məsələn, ., !, @) olmalıdır.";

        if (password is null)
        {
            return error;
        }

        int digitCount = 0;
        bool hasUppercase = false;
        bool hasSpecialCharacter = false;

        foreach (char character in password)
        {
            if (char.IsDigit(character))
            {
                digitCount++;
            }
            else if (char.IsUpper(character))
            {
                hasUppercase = true;
            }
            else if (char.IsPunctuation(character) || char.IsSymbol(character))
            {
                hasSpecialCharacter = true;
            }
        }

        if (digitCount < 8)
        {
            return error;
        }
        else if (!hasUppercase)
        {
            return error;
        }
        else if (!hasSpecialCharacter)
        {
            return error;
        }
        else
        {
            return null;
        }
    }

    internal static string ValidateAddress(string address)
    {
        if (string.IsNullOrWhiteSpace(address))
        {
            return "Ünvan boş ola bilməz.";
        }
        else
        {
            return null;
        }
    }

    internal static string ValidateGender(string gender)
    {
        if (gender is not null)
        {
            string value = gender.Trim().Replace('İ', 'i').Replace('I', 'ı').ToLowerInvariant();
            if (value is "kişi" or "kisi" or "qadın" or "qadin")
            {
                return null;
            }
        }

        return "Düzgün cins daxil et (kişi və ya qadın).";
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

        if (atPosition != -1 && lastDomainDot != -1 && lastDomainDot < email.Length - 1)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
