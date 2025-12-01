public interface IGarage<List> : IEnumerable<List> where List : IVehicle
{
    int Capacity { get; }
    int Count { get; }
    bool Park(List vehicle, out string message);
    bool Remove(string registrationNumber, out string message);
    List FindByRegistration(string registrationNumber);
    IEnumerable<List> Search(Func<List, bool> predicate);
    Dictionary<string, int> GetVehicleTypeCounts();
}