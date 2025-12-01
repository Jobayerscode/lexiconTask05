public class ConsoleUI
{
    private readonly IHandler handler;
    private readonly VehicleOperations vehicleOps;
    private readonly SearchOperations searchOps;

    public ConsoleUI(IHandler handler)
    {
        this.handler = handler ?? throw new ArgumentNullException(nameof(handler));
        this.vehicleOps = new VehicleOperations(handler);
        this.searchOps = new SearchOperations(handler);
    }

    public void Run()
    {
        MenuDisplay.ShowWelcome();

        bool running = true;

        while (running)
        {
            MenuDisplay.ShowMainMenu();
            running = HandleMainMenu();
        }

        MenuDisplay.ShowGoodbye();
    }

    private bool HandleMainMenu()
    {
        string choice = InputHelper.GetMenuChoice("\nEnter your choice: ");

        switch (choice)
        {
            case "1":
                vehicleOps.CreateGarage();
                break;
            case "2":
                vehicleOps.ListAllVehicles();
                break;
            case "3":
                vehicleOps.ListVehicleTypes();
                break;
            case "4":
                vehicleOps.ParkVehicle();
                break;
            case "5":
                vehicleOps.RemoveVehicle();
                break;
            case "6":
                vehicleOps.FindVehicle();
                break;
            case "7":
                searchOps.SearchVehicles();
                break;
            case "8":
                vehicleOps.PopulateGarage();
                break;
            case "0":
                return false;
            default:
                MenuDisplay.ShowInvalidChoice();
                break;
        }

        return true;
    }
}
