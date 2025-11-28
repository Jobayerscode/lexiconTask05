public class Motorcycle : Vehicle
{
    public double CylinderVolume { get; private set; }

    public Motorcycle(string reg, string color, int wheels, double cylinderVolume)
        : base(reg, color, wheels)
    {
        CylinderVolume = cylinderVolume;
    }

    public override string ToString()
    {
        return base.ToString() + $" | Cylinder(cc): {CylinderVolume}";
    }
}
