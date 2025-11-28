public abstract class Vehicle : IVehicle
{
    public string RegistrationNumber { get; protected set; }
    public string Color { get; protected set; }
    public int Wheels { get; protected set; }

    public virtual string TypeName => GetType().Name;

    protected Vehicle(string registrationNumber, string color, int wheels)
    {
        RegistrationNumber = registrationNumber.Trim();
        Color = color;
        Wheels = wheels;
    }

    public override string ToString()
    {
        return $"{TypeName} | Reg: {RegistrationNumber} | Color: {Color} | Wheels: {Wheels}";
    }
}