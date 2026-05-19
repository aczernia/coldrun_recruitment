using Trucks.Application.Dtos;
using Trucks.Domain;

namespace Trucks.Application.Repositories
{
    public interface ITruckRepository
    {
        Task AddTruckAsync(Truck truck, CancellationToken cancellationToken);
        Task<IEnumerable<Truck>> GetAllTrucksAsync(CancellationToken cancellationToken);
        Task<IEnumerable<Truck>> GetTrucksAsync(TruckQueryParameters queryParameters, CancellationToken cancellationToken);
        Task<Truck?> GetTruckByIdAsync(Guid id, CancellationToken cancellationToken);
        Task<Truck?> GetTruckByCodeAsync(string code, CancellationToken cancellationToken);
        Task DeleteTruckByIdAsync(Truck truck, CancellationToken cancellationToken);
        Task UpdateTruckAsync(Truck truck, CancellationToken cancellationToken);
    }
}
