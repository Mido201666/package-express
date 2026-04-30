using System;

class Program
{
    static void Main(string[] args)
    {
        // Step 1: Display welcome message
        Console.WriteLine("Welcome to Package Express. Please follow the instructions below.");

        // Step 2: Ask user for package weight
        Console.Write("Please enter the package weight: ");
        float weight = float.Parse(Console.ReadLine());

        // Step 3: If weight is over 50, show error and end program
        if (weight > 50)
        {
            Console.WriteLine("Package too heavy to be shipped via Package Express. Have a good day.");
            return;
        }

        // Step 4: Ask user for package width
        Console.Write("Please enter the package width: ");
        float width = float.Parse(Console.ReadLine());

        // Step 5: Ask user for package height
        Console.Write("Please enter the package height: ");
        float height = float.Parse(Console.ReadLine());

        // Step 6: Ask user for package length
        Console.Write("Please enter the package length: ");
        float length = float.Parse(Console.ReadLine());

        // Step 7: If total dimensions exceed 50, show error and end program
        if (width + height + length > 50)
        {
            Console.WriteLine("Package too big to be shipped via Package Express.");
            return;
        }

        // Step 8: Calculate quote: (width x height x length x weight) / 100
        float quote = (width * height * length * weight) / 100;

        // Step 9 & 10: Display the final quote as a dollar amount
        Console.WriteLine("Your estimated total for shipping this package is: $" + quote.ToString("F2"));
        Console.WriteLine("Thank you!");
    }
}
