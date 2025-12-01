public interface IHandler
{
    bool GarageExists { get; }
    
    void CreateGarage(int capacity);
    string ParkVehicle(IVehicle vehicle);
    string RemoveVehicle(string registrationNumber);
    IEnumerable<IVehicle> GetAllVehicles();
    Dictionary<string, int> GetVehicleTypeCounts();
    IVehicle FindVehicle(string registrationNumber);
    IEnumerable<IVehicle> SearchVehicles(Dictionary<string, string> criteria);
    string PopulateGarage(int numberOfVehicles);
}
