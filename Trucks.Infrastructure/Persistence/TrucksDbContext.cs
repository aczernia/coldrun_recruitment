using Microsoft.EntityFrameworkCore;
using Trucks.Domain;

namespace Trucks.Infrastructure.Persistence
{
    public class TrucksDbContext : DbContext
    {
        public TrucksDbContext(DbContextOptions<TrucksDbContext> options) : base(options) { }

        public DbSet<Truck> Trucks => Set<Truck>();
    }
}