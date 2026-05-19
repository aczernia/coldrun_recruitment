using Microsoft.EntityFrameworkCore;
using Trucks.Application.Dtos;
using Trucks.Application.Repositories;
using Trucks.Domain;
using Trucks.Infrastructure.Persistence;

namespace Trucks.Infrastructure.Repositories
{
    public class TruckRepository(TrucksDbContext trucksDbContext) : ITruckRepository
    {
        private readonly TrucksDbContext _trucksDbContext = trucksDbContext;

        public async Task AddTruckAsync(Truck truck, CancellationToken cancellationToken)
        {
            await _trucksDbContext.AddAsync(truck, cancellationToken);
            await _trucksDbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteTruckByIdAsync(Truck truck, CancellationToken cancellationToken)
        {
            _trucksDbContext.Set<Truck>().Remove(truck);
            await _trucksDbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task<IEnumerable<Truck>> GetAllTrucksAsync(CancellationToken cancellationToken)
        {
            return await _trucksDbContext.Set<Truck>().ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Truck>> GetTrucksAsync(TruckQueryParameters queryParameters, CancellationToken cancellationToken)
        {
            var query = _trucksDbContext.Set<Truck>().AsQueryable();

            if (!string.IsNullOrWhiteSpace(queryParameters.Name))
                query = query.Where(t => t.Name.Contains(queryParameters.Name));

            if (!string.IsNullOrWhiteSpace(queryParameters.Code))
                query = query.Where(t => t.Code.Contains(queryParameters.Code));

            if (queryParameters.Status.HasValue)
                query = query.Where(t => t.Status == queryParameters.Status.Value);

            query = queryParameters.SortBy?.ToLowerInvariant() switch
            {
                "code" => queryParameters.SortDescending ? query.OrderByDescending(t => t.Code) : query.OrderBy(t => t.Code),
                "status" => queryParameters.SortDescending ? query.OrderByDescending(t => t.Status) : query.OrderBy(t => t.Status),
                _ => queryParameters.SortDescending ? query.OrderByDescending(t => t.Name) : query.OrderBy(t => t.Name)
            };

            return await query.ToListAsync(cancellationToken);
        }

        public async Task<Truck?> GetTruckByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return await _trucksDbContext.Set<Truck>().FindAsync([id], cancellationToken);
        }

        public async Task UpdateTruckAsync(Truck truck, CancellationToken cancellationToken)
        {
            _trucksDbContext.Set<Truck>().Update(truck);
            await _trucksDbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task<Truck?> GetTruckByCodeAsync(string code, CancellationToken cancellationToken)
        {
            return await _trucksDbContext.Set<Truck>()
                .FirstOrDefaultAsync(t => t.Code == code, cancellationToken);
        }
    }
}
