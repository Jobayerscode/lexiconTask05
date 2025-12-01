public class Garage<T> : IGarage<T> where T : IVehicle
{
    private readonly T[] vehicles;
    
    public int Capacity { get; }
    public int Count { get; private set; }

    public Garage(int capacity)
    {
        if (capacity <= 0)
            throw new ArgumentException("Capacity must be greater than 0.", nameof(capacity));

        Capacity = capacity;
        vehicles = new T[capacity];
        Count = 0;
    }

    public bool Park(T vehicle, out string message)
    {
        if (vehicle == null)
        {
            message = "Vehicle cannot be null.";
            return false;
        }

        // Check if registration number already exists (case-insensitive)
        // Note: This check is now redundant due to RegistrationValidator,
        // but kept for additional safety at garage level
        if (FindByRegistration(vehicle.RegistrationNumber) != null)
        {
            message = $"A vehicle with registration number {vehicle.RegistrationNumber} already exists in the garage.";
            return false;
        }

        // Find first empty slot
        for (int i = 0; i < vehicles.Length; i++)
        {
            if (vehicles[i] == null)
            {
                vehicles[i] = vehicle;
                Count++;
                message = $"Successfully parked {vehicle.Type} with registration {vehicle.RegistrationNumber} in slot {i + 1}.";
                return true;
            }
        }

        message = "Garage is full. Cannot park vehicle.";
        return false;
    }

    public bool Remove(string registrationNumber, out string message)
    {
        if (string.IsNullOrWhiteSpace(registrationNumber))
        {
            message = "Registration number cannot be empty.";
            return false;
        }

        string normalizedReg = registrationNumber.Trim().ToUpperInvariant();

        for (int i = 0; i < vehicles.Length; i++)
        {
            if (vehicles[i] != null && vehicles[i].RegistrationNumber == normalizedReg)
            {
                var removedVehicle = vehicles[i];
                vehicles[i] = default(T);
                Count--;
                
                // Release the registration from the validator
                RegistrationValidator.Release(normalizedReg);
                
                message = $"Successfully removed {removedVehicle.Type} with registration {removedVehicle.RegistrationNumber}.";
                return true;
            }
        }

        message = $"No vehicle with registration number {registrationNumber} found in the garage.";
        return false;
    }

    public T FindByRegistration(string registrationNumber)
    {
        if (string.IsNullOrWhiteSpace(registrationNumber))
            return default(T);

        string normalizedReg = registrationNumber.Trim().ToUpperInvariant();

        foreach (var vehicle in vehicles)
        {
            if (vehicle != null && vehicle.RegistrationNumber == normalizedReg)
                return vehicle;
        }

        return default(T);
    }

    public IEnumerable<T> Search(Func<T, bool> predicate)
    {
        if (predicate == null)
            throw new ArgumentNullException(nameof(predicate));

        foreach (var vehicle in vehicles)
        {
            if (vehicle != null && predicate(vehicle))
                yield return vehicle;
        }
    }

    public Dictionary<string, int> GetVehicleTypeCounts()
    {
        var typeCounts = new Dictionary<string, int>();

        foreach (var vehicle in vehicles)
        {
            if (vehicle != null)
            {
                string type = vehicle.Type;
                if (typeCounts.ContainsKey(type))
                    typeCounts[type]++;
                else
                    typeCounts[type] = 1;
            }
        }

        return typeCounts;
    }

    // Enables foreach iteration over the garage
    public IEnumerator<T> GetEnumerator()
    {
        foreach (var vehicle in vehicles)
        {
            if (vehicle != null)
                yield return vehicle;
        }
    }

    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
