public class Bus : Vehicle
{
    public int NumberOfSeats { get; private set; }

    public Bus(string reg, string color, int wheels, int seats)
        : base(reg, color, wheels)
    {
        NumberOfSeats = seats;
    }

    public override string ToString()
    {
        return base.ToString() + $" | Seats: {NumberOfSeats}";
    }
}