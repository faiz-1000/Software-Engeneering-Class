using System.Collections.Generic;
using System.Linq;

public sealed class LoginService
{
    private readonly List<User> _users = new();

    public bool Register(string username, string password, out string message)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            message = "Username and password cannot be empty.";
            return false;
        }

        if (_users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
        {
            message = "That username is already taken.";
            return false;
        }

        if (password.Length < 6)
        {
            message = "Password must be at least 6 characters long.";
            return false;
        }

        _users.Add(new User(username.Trim(), password));
        message = "Registration successful!";
        return true;
    }

    public bool Login(string username, string password, out string message)
    {
        var user = _users.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        if (user is null)
        {
            message = "No user found with that username.";
            return false;
        }

        if (user.Password != password)
        {
            message = "Invalid password.";
            return false;
        }

        message = $"Welcome, {user.Username}! You are now logged in.";
        return true;
    }
}
