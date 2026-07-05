using System;

Console.Write("Enter an integer: ");
string? input = Console.ReadLine();

if (!int.TryParse(input, out int number))
{
    Console.WriteLine("Invalid input. Please enter a valid integer.");
    return;
}

string result = number % 2 == 0 ? "even" : "odd";
Console.WriteLine($"{number} is {result}.");
