public interface IHandler
{
    void CreateGarage(int capacity);
    bool GarageExists { get; }
    string AddVehicleFromInput();
    string RemoveVehicleByRegistration(string reg);
    IEnumerable<IVehicle> ListAllVehicles();
    IDictionary<string, int> ListTypesAndCounts();
    IVehicle FindVehicle(string reg);
    IEnumerable<IVehicle> SearchVehiclesByCriteria(Dictionary<string, string> criteria);
    string PopulateRandom(int number);
}