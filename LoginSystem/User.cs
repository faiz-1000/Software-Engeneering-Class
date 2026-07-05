public sealed class User
{
    public string Username { get; init; }
    public string Password { get; init; }

    public User(string username, string password)
    {
        Username = username;
        Password = password;
    }
}
