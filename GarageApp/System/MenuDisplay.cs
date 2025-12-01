public static class MenuDisplay
{
    public static void ShowWelcome()
    {
        Console.WriteLine("╔════════════════════════════════════════════╗");
        Console.WriteLine("║   WELCOME TO GARAGE MANAGEMENT SYSTEM      ║");
        Console.WriteLine("╚════════════════════════════════════════════╝");
        Console.WriteLine();
    }

    public static void ShowMainMenu()
    {
        Console.WriteLine("  1. Create new garage");
        Console.WriteLine("  2. List all parked vehicles");
        Console.WriteLine("  3. List vehicle types and counts");
        Console.WriteLine("  4. Park a new vehicle");
        Console.WriteLine("  5. Remove a vehicle");
        Console.WriteLine("  6. Find vehicle by registration");
        Console.WriteLine("  7. Search vehicles by properties");
        Console.WriteLine("  8. Populate garage with random vehicles");
        Console.WriteLine("  0. Exit application");
        Console.WriteLine("═══════════════════════════════════════");
    }

    public static void ShowVehicleTypeMenu()
    {
        Console.WriteLine("\n--- Park New Vehicle ---");
        Console.WriteLine("\nSelect vehicle type:");
        Console.WriteLine("  1. Airplane");
        Console.WriteLine("  2. Motorcycle");
        Console.WriteLine("  3. Car");
        Console.WriteLine("  4. Bus");
        Console.WriteLine("  5. Boat");
        Console.WriteLine("  0. Cancel");
    }

    public static void ShowGoodbye()
    {
        Console.WriteLine("\nThank you for using Garage Management System. Goodbye!");
    }

    public static void ShowNoGarageError()
    {
        Console.WriteLine("\n✗ No garage exists. Please create a garage first (Option 1).");
    }

    public static void ShowEmptyGarage()
    {
        Console.WriteLine("The garage is empty.");
    }

    public static void ShowSectionHeader(string header)
    {
        Console.WriteLine($"\n--- {header} ---");
    }

    public static void ShowSeparator(int length = 100)
    {
        Console.WriteLine(new string('-', length));
    }

    public static void ShowSuccess(string message)
    {
        Console.WriteLine($"\n✓ {message}");
    }

    public static void ShowError(string message)
    {
        Console.WriteLine($"\n✗ {message}");
    }

    public static void ShowInvalidChoice()
    {
        Console.WriteLine("Invalid choice. Please try again.");
    }
}
