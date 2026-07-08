using System;

class Program
{
    static void Main()
    {
        const string correctPin = "1234";
        decimal balance = 1000m;

        Console.WriteLine("Welcome to the standard ATM operations simulator.");

        // First PIN check before giving access to any operations.
        if (!VerifyPin(correctPin))
        {
            Console.WriteLine("Too many failed PIN attempts. Your session is blocked.");
            return;
        }

        // Main ATM menu loop.
        while (true)
        {
            Console.WriteLine("\nPlease choose an operation:");
            Console.WriteLine("1. Check balance");
            Console.WriteLine("2. Deposit");
            Console.WriteLine("3. Withdraw");
            Console.WriteLine("4. Transfer");
            Console.WriteLine("5. Exit");
            Console.Write("Enter option number: ");

            string? option = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(option))
            {
                Console.WriteLine("Invalid selection. Try again.");
                continue;
            }

            if (option == "5" || option.Equals("exit", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Thank you for using the ATM. Goodbye!");
                break;
            }

            // Ask for PIN again before each operation for security.
            if (!VerifyPin(correctPin))
            {
                Console.WriteLine("PIN verification failed. Returning to the main menu.");
                continue;
            }

            switch (option)
            {
                case "1":
                    DisplayBalance(balance);
                    break;
                case "2":
                    balance = Deposit(balance);
                    break;
                case "3":
                    balance = Withdraw(balance);
                    break;
                case "4":
                    balance = Transfer(balance);
                    break;
                default:
                    Console.WriteLine("Please choose a valid option from 1 to 5.");
                    break;
            }
        }
    }

    // Verify the PIN with up to three attempts.
    static bool VerifyPin(string expectedPin)
    {
        const int maxAttempts = 3;
        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            Console.Write("Enter your PIN: ");
            string? inputPin = Console.ReadLine()?.Trim();

            if (inputPin == expectedPin)
            {
                return true;
            }

            int remaining = maxAttempts - attempt;
            Console.WriteLine(remaining > 0
                ? $"Incorrect PIN. {remaining} attempt(s) remaining."
                : "Incorrect PIN.");
        }

        return false;
    }

    static void DisplayBalance(decimal balance)
    {
        Console.WriteLine($"Your current balance is {balance:C}.");
    }

    static decimal Deposit(decimal balance)
    {
        Console.Write("Enter deposit amount: ");
        string? input = Console.ReadLine();

        if (!decimal.TryParse(input, out decimal amount) || amount <= 0)
        {
            Console.WriteLine("Deposit failed. Enter a valid positive amount.");
            return balance;
        }

        balance += amount;
        Console.WriteLine($"Deposit successful. New balance: {balance:C}.");
        return balance;
    }

    static decimal Withdraw(decimal balance)
    {
        Console.Write("Enter withdrawal amount: ");
        string? input = Console.ReadLine();

        if (!decimal.TryParse(input, out decimal amount) || amount <= 0)
        {
            Console.WriteLine("Withdrawal failed. Enter a valid positive amount.");
            return balance;
        }

        if (amount > balance)
        {
            Console.WriteLine("Withdrawal failed. Insufficient funds.");
            return balance;
        }

        balance -= amount;
        Console.WriteLine($"Withdrawal successful. New balance: {balance:C}.");
        return balance;
    }

    static decimal Transfer(decimal balance)
    {
        Console.Write("Enter destination account number: ");
        string? destinationAccount = Console.ReadLine()?.Trim();

        if (string.IsNullOrEmpty(destinationAccount))
        {
            Console.WriteLine("Transfer failed. Destination account number is required.");
            return balance;
        }

        Console.Write("Enter transfer amount: ");
        string? input = Console.ReadLine();

        if (!decimal.TryParse(input, out decimal amount) || amount <= 0)
        {
            Console.WriteLine("Transfer failed. Enter a valid positive amount.");
            return balance;
        }

        if (amount > balance)
        {
            Console.WriteLine("Transfer failed. Insufficient funds.");
            return balance;
        }

        balance -= amount;
        Console.WriteLine($"Transfer successful to account {destinationAccount}. New balance: {balance:C}.");
        return balance;
    }
}
