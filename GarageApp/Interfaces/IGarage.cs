public interface IGarage<T> : IEnumerable<T> where T : IVehicle
{
    int Capacity { get; }
    int Count { get; }
    bool Add(T vehicle, out string message);
    bool Remove(string registrationNumber, out string message);
    T Find(string registrationNumber);
    IEnumerable<T> Search(System.Func<T, bool> predicate);
    IDictionary<string, int> CountByType();
    void Populate(IEnumerable<T> items, out string message);
}