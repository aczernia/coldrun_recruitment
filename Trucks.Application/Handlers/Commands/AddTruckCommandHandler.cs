using MediatR;
using Trucks.Application.Commands;
using Trucks.Application.Dtos;
using Trucks.Application.Repositories;
using Trucks.Domain;
using Trucks.Domain.Exceptions;

namespace Trucks.Application.Handlers.Commands
{
    public class AddTruckCommandHandler(ITruckRepository truckRepository) : IRequestHandler<AddTruckCommand, CreateTruckOutputModel>
    {
        private readonly ITruckRepository _truckRepository = truckRepository;

        public async Task<CreateTruckOutputModel> Handle(AddTruckCommand request, CancellationToken cancellationToken)
        {
            var existing = await _truckRepository.GetTruckByCodeAsync(request.Code, cancellationToken);
            if (existing is not null)
                throw new DuplicateTruckCodeException(request.Code);

            var id = Guid.NewGuid();
            var truck = new Truck(id, request.Code, request.Name, request.Description);
            await _truckRepository.AddTruckAsync(truck, cancellationToken);
            return new CreateTruckOutputModel(id);
        }
    }
}
