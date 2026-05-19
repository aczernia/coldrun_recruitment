namespace Trucks.Domain.Exceptions
{
    public class ObjectNotFoundException(string message) : Exception(message)
    {
    }
}
