using System;

class DiscountCalculator
{
    static void Main()
    {
        Console.WriteLine("=== Discount Calculator ===\n");

        // Get the price of a single item.
        Console.Write("Enter the price of one item: $");
        if (!double.TryParse(Console.ReadLine(), out double unitPrice) || unitPrice <= 0)
        {
            Console.WriteLine("Invalid price entered. Please enter a number greater than 0.");
            return;
        }

        // Get the number of items purchased.
        Console.Write("Enter the quantity of items you want to buy: ");
        if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity <= 0)
        {
            Console.WriteLine("Invalid quantity entered. Please enter a whole number greater than 0.");
            return;
        }

        // Discount rules based on quantity:
        // 1-2 items: 0%
        // 3-5 items: 5%
        // 6-10 items: 10%
        // 11+ items: 15%
        double discountPercent;

        if (quantity <= 2)
        {
            discountPercent = 0;
        }
        else if (quantity <= 5)
        {
            discountPercent = 5;
        }
        else if (quantity <= 10)
        {
            discountPercent = 10;
        }
        else
        {
            discountPercent = 15;
        }

        double totalPrice = unitPrice * quantity;
        double discountAmount = totalPrice * (discountPercent / 100);
        double finalPrice = totalPrice - discountAmount;

        Console.WriteLine($"Discount Rate: {discountPercent}%");

        Console.WriteLine("\n--- Results ---");
        Console.WriteLine($"Quantity: {quantity}");
        Console.WriteLine($"Unit Price: ${unitPrice:F2}");
        Console.WriteLine($"Total Price: ${totalPrice:F2}");
        Console.WriteLine($"Total Discount: ${discountAmount:F2}");
        Console.WriteLine($"Final Price: ${finalPrice:F2}");
    }
}
