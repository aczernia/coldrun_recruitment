using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Trucks.Api;
using Trucks.Application.Repositories;
using Trucks.Infrastructure.Persistence;
using Trucks.Infrastructure.Repositories;

namespace Trucks.IntegrationTests
{
    public class TrucksApiFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            var dbName = $"TrucksTestDb_{Guid.NewGuid()}";

            builder.ConfigureTestServices(services =>
            {
                var descriptorsToRemove = services
                    .Where(d =>
                        d.ServiceType == typeof(DbContextOptions<TrucksDbContext>) ||
                        d.ServiceType == typeof(IDbContextOptionsConfiguration<TrucksDbContext>))
                    .ToList();

                foreach (var d in descriptorsToRemove)
                    services.Remove(d);

                services.AddDbContext<TrucksDbContext>(options =>
                    options.UseInMemoryDatabase(dbName));

                services.AddScoped<ITruckRepository, TruckRepository>();
            });
        }
    }
}