namespace RegistrationApp.Models;

public abstract class Person
{
    public string Name { get; }
    public string Email { get; }
    public string Address { get; }
    public string Gender { get; }

    protected Person(string name, string email, string address, string gender)
    {
        Name = name;
        Email = email;
        Address = address;
        Gender = gender;
    }

    public abstract string GetDisplayName();

    public virtual string GetWelcomeMessage()
    {
        return $"Qeydiyyat uğurludur. Xoş gəldin, {GetDisplayName()}!";
    }
}
