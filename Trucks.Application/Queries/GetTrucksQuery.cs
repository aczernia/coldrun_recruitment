using MediatR;
using Trucks.Application.Dtos;

namespace Trucks.Application.Queries
{
    public record GetTrucksQuery(TruckQueryParameters QueryParameters) : IRequest<IEnumerable<TruckOutputModel>>;
}
