using MediatR;
using Trucks.Application.Dtos;
using Trucks.Application.Queries;
using Trucks.Application.Repositories;

namespace Trucks.Application.Handlers.Queries
{
    public class GetTrucksQueryHandler(ITruckRepository truckRepository) : IRequestHandler<GetTrucksQuery, IEnumerable<TruckOutputModel>>
    {
        private readonly ITruckRepository _truckRepository = truckRepository;

        public async Task<IEnumerable<TruckOutputModel>> Handle(GetTrucksQuery request, CancellationToken cancellationToken)
        {
            var trucks = await _truckRepository.GetTrucksAsync(request.QueryParameters, cancellationToken);
            return trucks.Select(t => new TruckOutputModel(t.Id, t.Code, t.Name, t.Description, t.Status));
        }
    }
}
