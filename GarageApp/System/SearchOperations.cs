

public class SearchOperations
{
    private readonly IHandler handler;

    public SearchOperations(IHandler handler)
    {
        this.handler = handler ?? throw new ArgumentNullException(nameof(handler));
    }

    public void SearchVehicles()
    {
        if (!handler.GarageExists)
        {
            MenuDisplay.ShowNoGarageError();
            return;
        }

        MenuDisplay.ShowSectionHeader("Search Vehicles");
        Console.WriteLine("Enter search criteria (leave blank to skip):\n");

        var criteria = CollectSearchCriteria();

        if (criteria.Count == 0)
        {
            MenuDisplay.ShowError("No search criteria provided.");
            return;
        }

        var results = handler.SearchVehicles(criteria).ToList();

        DisplaySearchResults(results);
    }

    private Dictionary<string, string> CollectSearchCriteria()
    {
        var criteria = new Dictionary<string, string>();

        // Basic properties
        Console.Write("Color: ");
        AddCriteriaIfNotEmpty(criteria, "color", Console.ReadLine());

        Console.Write("Number of wheels: ");
        AddCriteriaIfNotEmpty(criteria, "wheels", Console.ReadLine());

        Console.Write("Vehicle type (Airplane/Motorcycle/Car/Bus/Boat): ");
        AddCriteriaIfNotEmpty(criteria, "type", Console.ReadLine());

        Console.Write("Registration number: ");
        AddCriteriaIfNotEmpty(criteria, "registration", Console.ReadLine());

        // Type-specific properties
        Console.WriteLine("\nType-specific properties:");
        
        Console.Write("Fuel type (for Cars - Gasoline/Diesel/Electric/Hybrid): ");
        AddCriteriaIfNotEmpty(criteria, "fueltype", Console.ReadLine());

        Console.Write("Number of engines (for Airplanes): ");
        AddCriteriaIfNotEmpty(criteria, "engines", Console.ReadLine());

        Console.Write("Cylinder volume (for Motorcycles): ");
        AddCriteriaIfNotEmpty(criteria, "cylindervolume", Console.ReadLine());

        Console.Write("Number of seats (for Buses): ");
        AddCriteriaIfNotEmpty(criteria, "seats", Console.ReadLine());

        Console.Write("Length in meters (for Boats): ");
        AddCriteriaIfNotEmpty(criteria, "length", Console.ReadLine());

        return criteria;
    }

    private void DisplaySearchResults(List<IVehicle> results)
    {
        Console.WriteLine($"\n--- Search Results ---");
        Console.WriteLine($"Found {results.Count} vehicle(s):\n");

        if (results.Count > 0)
        {
            MenuDisplay.ShowSeparator();
            int index = 1;
            foreach (var vehicle in results)
            {
                Console.WriteLine($"{index,3}. {vehicle}");
                index++;
            }
            MenuDisplay.ShowSeparator();
        }
    }

    private void AddCriteriaIfNotEmpty(Dictionary<string, string> criteria, string key, string value)
    {
        if (!string.IsNullOrWhiteSpace(value))
            criteria[key] = value.Trim();
    }
}
