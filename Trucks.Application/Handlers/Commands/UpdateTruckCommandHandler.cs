using MediatR;
using Trucks.Application.Commands;
using Trucks.Application.Dtos;
using Trucks.Application.Repositories;
using Trucks.Domain.Exceptions;

namespace Trucks.Application.Handlers.Commands
{
    public class UpdateTruckCommandHandler(ITruckRepository truckRepository) : IRequestHandler<UpdateTruckCommand, TruckOutputModel>
    {
        private readonly ITruckRepository _truckRepository = truckRepository;

        public async Task<TruckOutputModel> Handle(UpdateTruckCommand request, CancellationToken cancellationToken)
        {
            var truck = await _truckRepository.GetTruckByIdAsync(request.Id, cancellationToken)
                ?? throw new ObjectNotFoundException($"Truck with id {request.Id} not found.");

            var existing = await _truckRepository.GetTruckByCodeAsync(request.Code, cancellationToken);
            if (existing is not null && existing.Id != request.Id)
                throw new DuplicateTruckCodeException(request.Code);

            truck.Update(request.Code, request.Name, request.Description);

            if (request.Status.HasValue)
                truck.ChangeStatus(request.Status.Value);

            await _truckRepository.UpdateTruckAsync(truck, cancellationToken);

            return new TruckOutputModel(truck.Id, truck.Code, truck.Name, truck.Description, truck.Status);
        }
    }
}
