using MediatR;
using Trucks.Application.Commands;
using Trucks.Application.Repositories;
using Trucks.Domain.Exceptions;

namespace Trucks.Application.Handlers.Commands
{
    public class DeleteTruckCommandHandler(ITruckRepository truckRepository) : IRequestHandler<DeleteTruckCommand>
    {
        private readonly ITruckRepository _truckRepository = truckRepository;

        public async Task Handle(DeleteTruckCommand request, CancellationToken cancellationToken)
        {
            var truck = await _truckRepository.GetTruckByIdAsync(request.Id, cancellationToken)
                ?? throw new ObjectNotFoundException($"Truck with id {request.Id} not found.");
            await _truckRepository.DeleteTruckByIdAsync(truck, cancellationToken);
        }
    }
}
