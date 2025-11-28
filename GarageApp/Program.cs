class Program
    {
        static void Main(string[] args)
        {
            var handler = new GarageHandler();
            var ui = new ConsoleUI(handler);
            ui.Start();
        }
    }
