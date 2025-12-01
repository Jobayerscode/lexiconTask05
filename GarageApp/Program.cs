class Program
{
    static void Main(string[] args)
    {
        try
        {
            IHandler handler = new GarageHandler();
            ConsoleUI ui = new ConsoleUI(handler);
            ui.Run();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nCritical error: {ex.Message}");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
