public class GarageHandler : IHandler
{
    private IGarage<IVehicle> garage;

    public bool GarageExists => garage != null;

    public void CreateGarage(int capacity)
    {
        if (capacity <= 0)
            throw new ArgumentException("Capacity must be greater than 0.", nameof(capacity));

        // Clear old registrations if creating new garage
        RegistrationValidator.Clear();
        
        garage = new Garage<IVehicle>(capacity);
    }

    public string ParkVehicle(IVehicle vehicle)
    {
        if (!GarageExists)
            return "Error: No garage exists. Please create a garage first.";

        if (vehicle == null)
            return "Error: Vehicle cannot be null.";

        bool success = garage.Park(vehicle, out string message);
        return message;
    }

    public string RemoveVehicle(string registrationNumber)
    {
        if (!GarageExists)
            return "Error: No garage exists. Please create a garage first.";

        bool success = garage.Remove(registrationNumber, out string message);
        return message;
    }

    public IEnumerable<IVehicle> GetAllVehicles()
    {
        if (!GarageExists)
            return Enumerable.Empty<IVehicle>();

        return garage.ToList();
    }

    public Dictionary<string, int> GetVehicleTypeCounts()
    {
        if (!GarageExists)
            return new Dictionary<string, int>();

        return garage.GetVehicleTypeCounts();
    }

    public IVehicle FindVehicle(string registrationNumber)
    {
        if (!GarageExists)
            return null;

        return garage.FindByRegistration(registrationNumber);
    }

    public IEnumerable<IVehicle> SearchVehicles(Dictionary<string, string> criteria)
    {
        if (!GarageExists || criteria == null || criteria.Count == 0)
            return Enumerable.Empty<IVehicle>();

        return garage.Search(vehicle => MatchesCriteria(vehicle, criteria));
    }

    public string PopulateGarage(int numberOfVehicles)
    {
        if (!GarageExists)
            return "Error: No garage exists. Please create a garage first.";

        if (numberOfVehicles <= 0)
            return "Error: Number of vehicles must be greater than 0.";

        var random = new Random();
        var colors = new[] { "Red", "Blue", "Black", "White", "Green", "Yellow", "Silver", "Pink", "Orange", "Purple" };
        int successCount = 0;
        int failCount = 0;

        for (int i = 0; i < numberOfVehicles; i++)
        {
            if (garage.Count >= garage.Capacity)
                break;

            try
            {
                IVehicle vehicle = GenerateRandomVehicle(random, colors);
                if (garage.Park(vehicle, out _))
                    successCount++;
                else
                    failCount++;
            }
            catch (ArgumentException)
            {
                // Registration already exists, try again
                failCount++;
            }
            catch
            {
                // Skip other invalid vehicles
                failCount++;
            }
        }

        string result = $"Successfully added garage with {successCount} vehicles.";
        if (failCount > 0)
            result += $" ({failCount} failed due to duplicate registrations or other errors)";
        
        return result;
    }

    private bool MatchesCriteria(IVehicle vehicle, Dictionary<string, string> criteria)
    {
        foreach (var criterion in criteria)
        {
            string key = criterion.Key.ToLowerInvariant();
            string value = criterion.Value?.Trim();

            if (string.IsNullOrWhiteSpace(value))
                continue;

            switch (key)
            {
                case "color":
                    if (!vehicle.Color.Equals(value, StringComparison.OrdinalIgnoreCase))
                        return false;
                    break;

                case "wheels":
                    if (int.TryParse(value, out int wheels) && vehicle.Wheels != wheels)
                        return false;
                    break;

                case "type":
                    if (!vehicle.Type.Equals(value, StringComparison.OrdinalIgnoreCase))
                        return false;
                    break;

                case "registration":
                    if (!vehicle.RegistrationNumber.Equals(value.ToUpperInvariant(), StringComparison.OrdinalIgnoreCase))
                        return false;
                    break;

                case "fueltype":
                    if (vehicle is Car car)
                    {
                        if (Enum.TryParse<FuelType>(value, true, out var fuelType) && car.Fuel != fuelType)
                            return false;
                    }
                    else
                        return false;
                    break;

                case "engines":
                    if (vehicle is Airplane airplane)
                    {
                        if (int.TryParse(value, out int engines) && airplane.NumberOfEngines != engines)
                            return false;
                    }
                    else
                        return false;
                    break;

                case "cylindervolume":
                    if (vehicle is Motorcycle motorcycle)
                    {
                        if (double.TryParse(value, out double volume) && Math.Abs(motorcycle.CylinderVolume - volume) > 0.01)
                            return false;
                    }
                    else
                        return false;
                    break;

                case "seats":
                    if (vehicle is Bus bus)
                    {
                        if (int.TryParse(value, out int seats) && bus.NumberOfSeats != seats)
                            return false;
                    }
                    else
                        return false;
                    break;

                case "length":
                    if (vehicle is Boat boat)
                    {
                        if (double.TryParse(value, out double length) && Math.Abs(boat.Length - length) > 0.01)
                            return false;
                    }
                    else
                        return false;
                    break;
            }
        }

        return true;
    }

    private IVehicle GenerateRandomVehicle(Random random, string[] colors)
    {
        // Generate unique registration - retry if needed
        string regNumber;
        int attempts = 0;
        do
        {
            regNumber = GenerateRandomRegistration(random);
            attempts++;
        } while (RegistrationValidator.IsUsed(regNumber) && attempts < 100);

        if (attempts >= 100)
            throw new InvalidOperationException("Could not generate unique registration after 100 attempts.");

        string color = colors[random.Next(colors.Length)];
        int vehicleType = random.Next(5);

        return vehicleType switch
        {
            0 => new Airplane(regNumber, color, random.Next(6, 20), random.Next(2, 5)),
            1 => new Motorcycle(regNumber, color, 2, random.Next(50, 1200)),
            2 => new Car(regNumber, color, 4, (FuelType)random.Next(4)),
            3 => new Bus(regNumber, color, random.Next(4, 8), random.Next(20, 80)),
            4 => new Boat(regNumber, color, 0, Math.Round(random.NextDouble() * 40 + 5, 2)),
            _ => new Car(regNumber, color, 4, FuelType.Gasoline)
        };
    }

    private string GenerateRandomRegistration(Random random)
    {
        char[] letters = new char[3];
        for (int i = 0; i < 3; i++)
        {
            letters[i] = (char)('A' + random.Next(26));
        }
        int numbers = random.Next(100, 1000);
        return new string(letters) + numbers;
    }
}
