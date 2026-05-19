using MediatR;
using Trucks.Application.Dtos;
using Trucks.Application.Queries;
using Trucks.Application.Repositories;

namespace Trucks.Application.Handlers.Queries
{
    public class GetAllTrucksQueryHandler(ITruckRepository truckRepository) : IRequestHandler<GetAllTrucksQuery, IEnumerable<TruckOutputModel>>
    {
        private readonly ITruckRepository _truckRepository = truckRepository;

        public async Task<IEnumerable<TruckOutputModel>> Handle(GetAllTrucksQuery request, CancellationToken cancellationToken)
        {
            var trucks = await _truckRepository.GetAllTrucksAsync(cancellationToken);
            return trucks.Select(t => new TruckOutputModel(t.Id, t.Code, t.Name, t.Description, t.Status));
        }
    }
}
