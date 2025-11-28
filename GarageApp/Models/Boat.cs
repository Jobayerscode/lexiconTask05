public class Boat : Vehicle
{
    public double Length { get; private set; }

    public Boat(string reg, string color, int wheels, double length)
        : base(reg, color, wheels)
    {
        Length = length;
    }

    public override string ToString()
    {
        return base.ToString() + $" | Length(m): {Length}";
    }
}