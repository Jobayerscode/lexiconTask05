public abstract class Vehicle : IVehicle
{
    public string RegistrationNumber { get; }
    public string Color { get; }
    public int Wheels { get; }
    public virtual string Type => GetType().Name;

    protected Vehicle(string registrationNumber, string color, int wheels)
    {
        if (string.IsNullOrWhiteSpace(registrationNumber))
            throw new ArgumentException("Registration number cannot be empty.", nameof(registrationNumber));

        if (wheels < 0)
            throw new ArgumentException("Number of wheels cannot be negative.", nameof(wheels));

        // Normalize registration number
        string normalizedReg = registrationNumber.Trim().ToUpperInvariant();

        // Ensure registration is unique using the validator
        RegistrationValidator.EnsureUnique(normalizedReg);

        RegistrationNumber = normalizedReg;
        Color = string.IsNullOrWhiteSpace(color) ? "Unknown" : color.Trim();
        Wheels = wheels;
    }

    public override string ToString()
    {
        return $"{Type,-12} | Reg: {RegistrationNumber,-10} | Color: {Color,-10} | Wheels: {Wheels}";
    }
}
