using RegistrationApp.Models;
using RegistrationApp.Services;

var registrations = new RegistrationService();
Console.InputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== Qeydiyyat ===");
Console.WriteLine("Çıxmaq üçün ad yerinə /exit yaz.");

while (true)
{
    string name = ReadField("\nAd: ", User.ValidateName, allowExit: true);
    if (name is null) break;

    string email = ReadField("E-poçt: ", registrations.ValidateEmail);
    if (email is null) break;

    string password = ReadField("Parol: ", User.ValidatePassword);
    if (password is null) break;

    string address = ReadField("Ünvan: ", User.ValidateAddress);
    if (address is null) break;

    string gender = ReadField("Cins (kişi/qadın): ", User.ValidateGender);
    if (gender is null) break;

    if (!registrations.TryRegister(name, email, password, address, gender,
        out User user, out string error))
    {
        Console.WriteLine(error);
    }
    else
    {
        Console.WriteLine(user.GetWelcomeMessage());
    }
}

static string ReadField(string prompt, Func<string, string> validate, bool allowExit = false)
{
    while (true)
    {
        Console.Write(prompt);
        string value = Console.ReadLine();
        if (value is null || (allowExit && value.Trim() == "/exit"))
        {
            return null;
        }

        string error = validate(value);
        if (error is null)
        {
            return value;
        }
        else
        {
            Console.WriteLine(error);
        }
    }
}
