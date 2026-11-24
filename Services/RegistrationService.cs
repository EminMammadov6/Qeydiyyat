using RegistrationApp.Models;

namespace RegistrationApp.Services;

public sealed class RegistrationService
{
    private readonly User[] _users = new User[100];
    private int _userCount;

    internal string ValidateEmail(string email)
    {
        string error = User.ValidateEmail(email);
        if (error is not null)
        {
            return error;
        }
        else
        {
            return GetDuplicateEmailError(email.Trim());
        }
    }

    public bool TryRegister(
        string name, string email, string password, string address, string gender,
        out User user, out string error)
    {
        if (!User.TryCreate(name, email, password, address, gender, out user, out error))
        {
            return false;
        }

        string duplicateEmailError = GetDuplicateEmailError(user.Email);
        if (duplicateEmailError is not null)
        {
            user = null;
            error = duplicateEmailError;
            return false;
        }

        if (_userCount == _users.Length)
        {
            user = null;
            error = "Qeydiyyat üçün yer qalmayıb.";
            return false;
        }

        _users[_userCount] = user;
        _userCount++;
        return true;
    }

    private string GetDuplicateEmailError(string email)
    {
        for (int index = 0; index < _userCount; index++)
        {
            if (string.Equals(_users[index].Email, email, StringComparison.OrdinalIgnoreCase))
            {
                return "Bu e-poçt ünvanı artıq qeydiyyatdan keçib.";
            }
        }

        return null;
    }
}
