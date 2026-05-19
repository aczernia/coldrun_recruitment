using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Trucks.Api.Controllers;
using Trucks.Application.Commands;
using Trucks.Application.Dtos;
using Trucks.Application.Queries;
using Trucks.Domain;
using Trucks.Domain.Exceptions;

namespace Trucks.UnitTests.Api
{
    public class TrucksControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly TrucksController _controller;

        public TrucksControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _controller = new TrucksController(_mediatorMock.Object);
        }

        [Fact]
        public async Task Create_ValidInput_Returns201CreatedAtAction()
        {
            var input = new CreateTruckInputModel("CODE-1", "Truck", null);
            var newId = Guid.NewGuid();
            _mediatorMock
                .Setup(m => m.Send(It.IsAny<AddTruckCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new CreateTruckOutputModel(newId));

            var result = await _controller.Create(input, CancellationToken.None);

            var createdResult = result.Should().BeOfType<CreatedAtActionResult>().Subject;
            createdResult.ActionName.Should().Be(nameof(_controller.GetById));
            var outputModel = createdResult.Value.Should().BeOfType<CreateTruckOutputModel>().Subject;
            outputModel.Id.Should().Be(newId);
        }

        [Fact]
        public async Task GetAll_ReturnsOkWithAllTrucks()
        {
            var trucks = new List<TruckOutputModel>
            {
                new TruckOutputModel(Guid.NewGuid(), "T-1", "Truck 1", null, TruckStatus.Loading),
                new TruckOutputModel(Guid.NewGuid(), "T-2", "Truck 2", "Desc", TruckStatus.AtJob)
            };
            _mediatorMock
                .Setup(m => m.Send(It.IsAny<GetAllTrucksQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(trucks);

            var result = await _controller.GetAll(CancellationToken.None);

            var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
            okResult.Value.Should().BeEquivalentTo(trucks);
        }

        [Fact]
        public async Task GetById_ExistingId_ReturnsOkWithTruck()
        {
            var id = Guid.NewGuid();
            var truck = new TruckOutputModel(id, "T-3", "Truck 3", null, TruckStatus.ToJob);
            _mediatorMock
                .Setup(m => m.Send(It.Is<GetTruckByIdQuery>(q => q.Id == id), It.IsAny<CancellationToken>()))
                .ReturnsAsync(truck);

            var result = await _controller.GetById(id, CancellationToken.None);

            var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
            okResult.Value.Should().BeEquivalentTo(truck);
        }

        [Fact]
        public async Task GetById_NotExistingId_Returns404NotFound()
        {
            var id = Guid.NewGuid();
            _mediatorMock
                .Setup(m => m.Send(It.IsAny<GetTruckByIdQuery>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new ObjectNotFoundException($"Truck with id {id} not found."));

            var result = await _controller.GetById(id, CancellationToken.None);

            result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task Create_DuplicateCode_Returns409Conflict()
        {
            var input = new CreateTruckInputModel("DUPE", "Truck", null);
            _mediatorMock
                .Setup(m => m.Send(It.IsAny<AddTruckCommand>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new DuplicateTruckCodeException("DUPE"));

            var result = await _controller.Create(input, CancellationToken.None);

            result.Should().BeOfType<ConflictObjectResult>();
        }

        [Fact]
        public async Task Update_DuplicateCode_Returns409Conflict()
        {
            var id = Guid.NewGuid();
            var input = new UpdateTruckInputModel("DUPE", "Truck", null, null);
            _mediatorMock
                .Setup(m => m.Send(It.IsAny<UpdateTruckCommand>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new DuplicateTruckCodeException("DUPE"));

            var result = await _controller.Update(id, input, CancellationToken.None);

            result.Should().BeOfType<ConflictObjectResult>();
        }
    }
}
