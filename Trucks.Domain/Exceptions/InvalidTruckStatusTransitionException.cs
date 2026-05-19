namespace Trucks.Domain.Exceptions
{
    public class InvalidTruckStatusTransitionException(TruckStatus from, TruckStatus to)
        : Exception($"Cannot transition from status '{from}' to '{to}'.")
    {
    }
}