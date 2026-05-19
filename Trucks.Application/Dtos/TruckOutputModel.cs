using Trucks.Domain;

namespace Trucks.Application.Dtos
{
    public record TruckOutputModel(Guid Id, string Code, string Name, string? Description, TruckStatus Status);
}
