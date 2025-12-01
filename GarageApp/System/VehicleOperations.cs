
public class VehicleOperations
{
    private readonly IHandler handler;

    public VehicleOperations(IHandler handler)
    {
        this.handler = handler ?? throw new ArgumentNullException(nameof(handler));
    }

    public void CreateGarage()
    {
        MenuDisplay.ShowSectionHeader("Create New Garage");
        
        int capacity = InputHelper.GetPositiveInteger("Enter garage capacity (number of parking spaces): ");
        
        try
        {
            handler.CreateGarage(capacity);
            MenuDisplay.ShowSuccess($"Successfully created garage with capacity of {capacity} vehicles.");
        }
        catch (Exception ex)
        {
            MenuDisplay.ShowError($"Error creating garage: {ex.Message}");
        }
    }

    public void ListAllVehicles()
    {
        if (!handler.GarageExists)
        {
            MenuDisplay.ShowNoGarageError();
            return;
        }

        MenuDisplay.ShowSectionHeader("All Parked Vehicles");
        
        var vehicles = handler.GetAllVehicles().ToList();

        if (vehicles.Count == 0)
        {
            MenuDisplay.ShowEmptyGarage();
            return;
        }

        Console.WriteLine($"\nTotal vehicles parked: {vehicles.Count}\n");
        MenuDisplay.ShowSeparator();

        int index = 1;
        foreach (var vehicle in vehicles)
        {
            Console.WriteLine($"{index,3}. {vehicle}");
            index++;
        }

        MenuDisplay.ShowSeparator();
    }

    public void ListVehicleTypes()
    {
        if (!handler.GarageExists)
        {
            MenuDisplay.ShowNoGarageError();
            return;
        }

        MenuDisplay.ShowSectionHeader("Vehicle Types and Counts");
        
        var typeCounts = handler.GetVehicleTypeCounts();

        if (typeCounts.Count == 0)
        {
            MenuDisplay.ShowEmptyGarage();
            return;
        }

        Console.WriteLine();
        foreach (var kvp in typeCounts.OrderBy(x => x.Key))
        {
            Console.WriteLine($"  {kvp.Key,-15}: {kvp.Value,3} vehicle(s)");
        }
    }

    public void ParkVehicle()
    {
        if (!handler.GarageExists)
        {
            MenuDisplay.ShowNoGarageError();
            return;
        }

        MenuDisplay.ShowVehicleTypeMenu();

        string choice = InputHelper.GetMenuChoice("\nEnter choice: ");

        if (choice == "0")
            return;

        try
        {
            IVehicle vehicle = CreateVehicleFromInput(choice);
            
            if (vehicle != null)
            {
                string result = handler.ParkVehicle(vehicle);
                Console.WriteLine($"\n{result}");
            }
        }
        catch (Exception ex)
        {
            MenuDisplay.ShowError($"Error: {ex.Message}");
        }
    }

    public void RemoveVehicle()
    {
        if (!handler.GarageExists)
        {
            MenuDisplay.ShowNoGarageError();
            return;
        }

        MenuDisplay.ShowSectionHeader("Remove Vehicle");
        string regNumber = InputHelper.GetNonEmptyString("Enter registration number: ");

        string result = handler.RemoveVehicle(regNumber);
        Console.WriteLine($"\n{result}");
    }

    public void FindVehicle()
    {
        if (!handler.GarageExists)
        {
            MenuDisplay.ShowNoGarageError();
            return;
        }

        MenuDisplay.ShowSectionHeader("Find Vehicle");
        string regNumber = InputHelper.GetNonEmptyString("Enter registration number: ");

        var vehicle = handler.FindVehicle(regNumber);

        if (vehicle == null)
        {
            MenuDisplay.ShowError($"No vehicle with registration number {regNumber} found.");
        }
        else
        {
            MenuDisplay.ShowSuccess("Vehicle found:");
            Console.WriteLine($"  {vehicle}");
        }
    }

    public void PopulateGarage()
    {
        if (!handler.GarageExists)
        {
            MenuDisplay.ShowNoGarageError();
            return;
        }

        MenuDisplay.ShowSectionHeader("Populate Garage");
        int count = InputHelper.GetPositiveInteger("How many random vehicles would you like to add? ");

        string result = handler.PopulateGarage(count);
        Console.WriteLine($"\n{result}");
    }

    private IVehicle CreateVehicleFromInput(string vehicleTypeChoice)
    {
        Console.WriteLine();
        string regNumber = InputHelper.GetNonEmptyString("Registration number: ").ToUpperInvariant();
        string color = InputHelper.GetNonEmptyString("Color: ");
        int wheels = InputHelper.GetNonNegativeInteger("Number of wheels: ");

        return vehicleTypeChoice switch
        {
            "1" => new Airplane(regNumber, color, wheels, 
                InputHelper.GetPositiveInteger("Number of engines: ")),
            
            "2" => new Motorcycle(regNumber, color, wheels, 
                InputHelper.GetPositiveDouble("Cylinder volume (cc): ")),
            
            "3" => new Car(regNumber, color, wheels, 
                InputHelper.GetFuelType()),
            
            "4" => new Bus(regNumber, color, wheels, 
                InputHelper.GetPositiveInteger("Number of seats: ")),
            
            "5" => new Boat(regNumber, color, wheels, 
                InputHelper.GetPositiveDouble("Length (meters): ")),
            
            _ => throw new InvalidOperationException("Invalid vehicle type choice.")
        };
    }
}
