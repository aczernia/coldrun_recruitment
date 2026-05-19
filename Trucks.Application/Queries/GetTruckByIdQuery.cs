using MediatR;
using Trucks.Application.Dtos;

namespace Trucks.Application.Queries
{
    public record GetTruckByIdQuery(Guid Id) : IRequest<TruckOutputModel?>;
}
