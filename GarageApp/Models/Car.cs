public enum FuelType 
{
    Gasoline, Diesel, Electric, Hybrid, Unknown
}
public class Car : Vehicle
{
    public FuelType Fuel { get; private set; }

    public Car(string reg, string color, int wheels, FuelType fuel)
        : base(reg, color, wheels)
    {
        Fuel = fuel;
    }

    public override string ToString()
    {
        return base.ToString() + $" | Fuel: {Fuel}";
    }
}