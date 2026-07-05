using System;

class Program
{
    static void Main()
    {
        decimal balance = 1000m;
        Console.WriteLine("Welcome to the ATM withdrawal simulator.");

        while (true)
        {
            Console.WriteLine($"\nCurrent balance: {balance:C}");
            Console.Write("Enter amount to withdraw or type 'exit' to quit: ");
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Please enter a valid amount or 'exit'.");
                continue;
            }

            if (input.Trim().Equals("exit", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Thank you for using the ATM simulator. Goodbye!");
                break;
            }

            if (!decimal.TryParse(input, out decimal amount) || amount <= 0)
            {
                Console.WriteLine("Please enter a positive numeric amount.");
                continue;
            }

            if (amount > balance)
            {
                Console.WriteLine("Insufficient funds. Please enter a smaller amount.");
                continue;
            }

            balance -= amount;
            Console.WriteLine($"Withdrawal successful. You withdrew {amount:C}.");

            if (balance == 0)
            {
                Console.WriteLine("Your balance is now zero. Exiting.");
                break;
            }
        }
    }
}
