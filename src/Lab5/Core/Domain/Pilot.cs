namespace Core.Domain;

public sealed class Pilot
{
    public Pilot(Guid id, string callSign, string login, string password)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(login);
        ArgumentException.ThrowIfNullOrWhiteSpace(password);

        Id = id;
        CallSign = callSign;
        Login = login;
        Password = password;
    }

    public Guid Id { get; }

    public string CallSign { get; }

    public string Login { get; }

    public string Password { get; }
}
