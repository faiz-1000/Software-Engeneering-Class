using System;

var loginService = new LoginService();

while (true)
{
    Console.Clear();
    Console.WriteLine("Login System");
    Console.WriteLine("1. Register");
    Console.WriteLine("2. Login");
    Console.WriteLine("3. Exit");
    Console.Write("Choose an option: ");

    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            RegisterUser(loginService);
            break;
        case "2":
            LoginUser(loginService);
            break;
        case "3":
            return;
        default:
            Console.WriteLine("Invalid selection. Press any key to try again.");
            Console.ReadKey(true);
            break;
    }
}

static void RegisterUser(LoginService loginService)
{
    Console.Clear();
    Console.WriteLine("Register");
    Console.Write("Username: ");
    var username = Console.ReadLine() ?? string.Empty;
    Console.Write("Password: ");
    var password = ReadPassword();

    if (loginService.Register(username, password, out var message))
    {
        Console.WriteLine(message);
    }
    else
    {
        Console.WriteLine($"Registration failed: {message}");
    }

    Pause();
}

static void LoginUser(LoginService loginService)
{
    Console.Clear();
    Console.WriteLine("Login");
    Console.Write("Username: ");
    var username = Console.ReadLine() ?? string.Empty;
    Console.Write("Password: ");
    var password = ReadPassword();

    if (loginService.Login(username, password, out var message))
    {
        Console.WriteLine(message);
    }
    else
    {
        Console.WriteLine($"Login failed: {message}");
    }

    Pause();
}

static string ReadPassword()
{
    var password = string.Empty;
    while (true)
    {
        var key = Console.ReadKey(true);
        if (key.Key == ConsoleKey.Enter)
        {
            Console.WriteLine();
            break;
        }

        if (key.Key == ConsoleKey.Backspace && password.Length > 0)
        {
            password = password[..^1];
            Console.Write("\b \b");
            continue;
        }

        if (!char.IsControl(key.KeyChar))
        {
            password += key.KeyChar;
            Console.Write("*");
        }
    }

    return password;
}

static void Pause()
{
    Console.WriteLine("Press any key to continue...");
    Console.ReadKey(true);
}
