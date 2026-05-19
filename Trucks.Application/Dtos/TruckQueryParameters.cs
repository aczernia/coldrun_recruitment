using Trucks.Domain;

namespace Trucks.Application.Dtos
{
    public class TruckQueryParameters
    {
        public string? Name { get; set; }
        public string? Code { get; set; }
        public TruckStatus? Status { get; set; }
        public string? SortBy { get; set; } = nameof(Truck.Name);
        public bool SortDescending { get; set; } = false;
    }
}
