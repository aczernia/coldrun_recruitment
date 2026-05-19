using MediatR;
using Trucks.Application.Dtos;

namespace Trucks.Application.Queries
{
    public record GetAllTrucksQuery : IRequest<IEnumerable<TruckOutputModel>>;
}
