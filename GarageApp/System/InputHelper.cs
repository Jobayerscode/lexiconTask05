public static class InputHelper
{
    public static string GetNonEmptyString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine()?.Trim();
            
            if (!string.IsNullOrWhiteSpace(input))
                return input;
            
            Console.WriteLine("✗ Input cannot be empty. Please try again.");
        }
    }

    public static int GetPositiveInteger(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value > 0)
                return value;
            
            Console.WriteLine("✗ Please enter a valid positive number.");
        }
    }

    public static int GetNonNegativeInteger(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value >= 0)
                return value;
            
            Console.WriteLine("✗ Please enter a valid non-negative number.");
        }
    }

    public static double GetPositiveDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (double.TryParse(Console.ReadLine(), out double value) && value > 0)
                return value;
            
            Console.WriteLine("✗ Please enter a valid positive number.");
        }
    }

    public static FuelType GetFuelType()
    {
        Console.WriteLine("Select fuel type:");
        Console.WriteLine("  1. Gasoline");
        Console.WriteLine("  2. Diesel");
        Console.WriteLine("  3. Electric");
        Console.WriteLine("  4. Hybrid");

        while (true)
        {
            Console.Write("Enter choice: ");
            string choice = Console.ReadLine()?.Trim();

            switch (choice)
            {
                case "1": return FuelType.Gasoline;
                case "2": return FuelType.Diesel;
                case "3": return FuelType.Electric;
                case "4": return FuelType.Hybrid;
                default:
                    Console.WriteLine("✗ Invalid choice. Please select 1-4.");
                    break;
            }
        }
    }

    public static string GetMenuChoice(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine()?.Trim();
    }

    public static bool GetYesNoResponse(string prompt)
    {
        Console.Write(prompt);
        string response = Console.ReadLine()?.Trim().ToLowerInvariant();
        return response == "y" || response == "yes";
    }
}
