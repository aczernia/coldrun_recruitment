namespace Trucks.Domain.Exceptions
{
    public class DuplicateTruckCodeException(string code) : Exception($"Truck with code '{code}' already exists.")
    {
    }
}
