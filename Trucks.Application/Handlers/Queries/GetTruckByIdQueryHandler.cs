using MediatR;
using Trucks.Application.Dtos;
using Trucks.Application.Queries;
using Trucks.Application.Repositories;
using Trucks.Domain.Exceptions;

namespace Trucks.Application.Handlers.Queries
{
    public class GetTruckByIdQueryHandler(ITruckRepository truckRepository) : IRequestHandler<GetTruckByIdQuery, TruckOutputModel?>
    {
        private readonly ITruckRepository _truckRepository = truckRepository;

        public async Task<TruckOutputModel?> Handle(GetTruckByIdQuery request, CancellationToken cancellationToken)
        {
            var truck = await _truckRepository.GetTruckByIdAsync(request.Id, cancellationToken);
            return truck is null
                ? throw new ObjectNotFoundException($"Truck with id {request.Id} not found.")
                : new TruckOutputModel(truck.Id, truck.Code, truck.Name, truck.Description, truck.Status);
        }
    }
}
