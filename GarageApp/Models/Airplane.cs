public class Airplane : Vehicle
{
    public int NumberOfEngines { get; private set; }

    public Airplane(string reg, string color, int wheels, int engines)
        : base(reg, color, wheels)
    {
        NumberOfEngines = engines;
    }

    public override string ToString()
    {
        return base.ToString() + $" | Engines: {NumberOfEngines}";
    }
}