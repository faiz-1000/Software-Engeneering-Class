using System;

class DiscountCalculator
{
    static void Main()
    {
        Console.WriteLine("=== Discount Calculator ===\n");
        
        // Get original price
        Console.Write("Enter the original price: $");
        double price = double.Parse(Console.ReadLine());
        
        // Get discount percentage
        Console.Write("Enter the discount percentage (%): ");
        double discountPercent = double.Parse(Console.ReadLine());
        
        // Calculate discount
        double discountAmount = price * (discountPercent / 100);
        double finalPrice = price - discountAmount;
        
        // Display results
        Console.WriteLine("\n--- Results ---");
        Console.WriteLine($"Original Price: ${price:F2}");
        Console.WriteLine($"Discount ({discountPercent}%): ${discountAmount:F2}");
        Console.WriteLine($"Final Price: ${finalPrice:F2}");
    }
}
