using MediatR;

namespace Trucks.Application.Commands
{
    public record DeleteTruckCommand(Guid Id) : IRequest;
}
