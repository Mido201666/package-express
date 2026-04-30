using System;

class Program
{
    static void Main(string[] args)
    {
        // Step 1: Welcome message (required as first line of output)
        Console.WriteLine("Welcome to Package Express. Please follow the instructions below.");

        // Step 2: Ask for package weight
        Console.Write("Please enter the package weight: ");
        float weight = float.Parse(Console.ReadLine());

        // Step 3: Check if weight exceeds limit
        if (weight > 50)
        {
            Console.WriteLine("Package too heavy to be shipped via Package Express. Have a good day.");
            return; // End program
        }

        // Step 4: Ask for package width
        Console.Write("Please enter the package width: ");
        float width = float.Parse(Console.ReadLine());

        // Step 5: Ask for package height
        Console.Write("Please enter the package height: ");
        float height = float.Parse(Console.ReadLine());

        // Step 6: Ask for package length
        Console.Write("Please enter the package length: ");
        float length = float.Parse(Console.ReadLine());

        // Step 7: Check if total dimensions exceed limit
        if (width + height + length > 50)
        {
            Console.WriteLine("Package too big to be shipped via Package Express.");
            return; // End program
        }

        // Step 8: Calculate the shipping quote
        // Formula: (width × height × length × weight) ÷ 100
        float quote = (width * height * length * weight) / 100;

        // Step 9 & 10: Display the quote formatted as a dollar amount
        Console.WriteLine($"Your estimated total for shipping this package is: ${quote:F2}");
        Console.WriteLine("Thank you!");
    }
}
