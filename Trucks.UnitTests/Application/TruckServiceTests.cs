using FluentAssertions;
using Moq;
using Trucks.Application.Commands;
using Trucks.Application.Dtos;
using Trucks.Application.Handlers.Commands;
using Trucks.Application.Handlers.Queries;
using Trucks.Application.Queries;
using Trucks.Application.Repositories;
using Trucks.Domain;

namespace Trucks.UnitTests.Application
{
    public class TruckHandlerTests
    {
        private readonly Mock<ITruckRepository> _repositoryMock;

        public TruckHandlerTests()
        {
            _repositoryMock = new Mock<ITruckRepository>();
        }

        [Fact]
        public async Task AddTruckCommandHandler_ValidInput_ReturnsOutputModelWithNewId()
        {
            var command = new AddTruckCommand("CODE-1", "Test Truck", "Description");
            _repositoryMock
                .Setup(r => r.AddTruckAsync(It.IsAny<Truck>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);
            var handler = new AddTruckCommandHandler(_repositoryMock.Object);

            var result = await handler.Handle(command, CancellationToken.None);

            result.Should().NotBeNull();
            result.Id.Should().NotBeEmpty();
        }

        [Fact]
        public async Task AddTruckCommandHandler_CallsRepositoryOnce()
        {
            var command = new AddTruckCommand("CODE-2", "Another Truck", null);
            var handler = new AddTruckCommandHandler(_repositoryMock.Object);

            await handler.Handle(command, CancellationToken.None);

            _repositoryMock.Verify(r => r.AddTruckAsync(
                It.Is<Truck>(t => t.Code == "CODE-2" && t.Name == "Another Truck"),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task GetAllTrucksQueryHandler_ReturnsAllTrucksAsMappedModels()
        {
            var trucks = new List<Truck>
            {
                new Truck(Guid.NewGuid(), "T-1", "Truck 1", null),
                new Truck(Guid.NewGuid(), "T-2", "Truck 2", "Desc")
            };
            _repositoryMock
                .Setup(r => r.GetAllTrucksAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(trucks);
            var handler = new GetAllTrucksQueryHandler(_repositoryMock.Object);

            var result = await handler.Handle(new GetAllTrucksQuery(), CancellationToken.None);

            result.Should().HaveCount(2);
            result.Should().Contain(t => t.Code == "T-1");
            result.Should().Contain(t => t.Code == "T-2");
        }

        [Fact]
        public async Task GetAllTrucksQueryHandler_EmptyRepository_ReturnsEmptyCollection()
        {
            _repositoryMock
                .Setup(r => r.GetAllTrucksAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(Enumerable.Empty<Truck>());
            var handler = new GetAllTrucksQueryHandler(_repositoryMock.Object);

            var result = await handler.Handle(new GetAllTrucksQuery(), CancellationToken.None);

            result.Should().BeEmpty();
        }

        [Fact]
        public async Task GetTruckByIdQueryHandler_ExistingId_ReturnsOutputModel()
        {
            var id = Guid.NewGuid();
            var truck = new Truck(id, "T-3", "Truck 3", "Desc");
            _repositoryMock
                .Setup(r => r.GetTruckByIdAsync(id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(truck);
            var handler = new GetTruckByIdQueryHandler(_repositoryMock.Object);

            var result = await handler.Handle(new GetTruckByIdQuery(id), CancellationToken.None);

            result.Should().NotBeNull();
            result!.Id.Should().Be(id);
            result.Code.Should().Be("T-3");
            result.Name.Should().Be("Truck 3");
            result.Description.Should().Be("Desc");
            result.Status.Should().Be(TruckStatus.Loading);
        }

        [Fact]
        public async Task GetTruckByIdQueryHandler_NotExistingId_ThrowsObjectNotFoundException()
        {
            _repositoryMock
                .Setup(r => r.GetTruckByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Truck?)null);
            var handler = new GetTruckByIdQueryHandler(_repositoryMock.Object);

            var act = () => handler.Handle(new GetTruckByIdQuery(Guid.NewGuid()), CancellationToken.None);

            await act.Should().ThrowAsync<Trucks.Domain.Exceptions.ObjectNotFoundException>();
        }

        [Fact]
        public async Task AddTruckCommandHandler_DuplicateCode_ThrowsDuplicateTruckCodeException()
        {
            var command = new AddTruckCommand("DUPLICATE", "Truck", null);
            _repositoryMock
                .Setup(r => r.GetTruckByCodeAsync("DUPLICATE", It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Truck(Guid.NewGuid(), "DUPLICATE", "Existing Truck", null));
            var handler = new AddTruckCommandHandler(_repositoryMock.Object);

            var act = () => handler.Handle(command, CancellationToken.None);

            await act.Should().ThrowAsync<Trucks.Domain.Exceptions.DuplicateTruckCodeException>();
            _repositoryMock.Verify(r => r.AddTruckAsync(It.IsAny<Truck>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task UpdateTruckCommandHandler_DuplicateCode_ThrowsDuplicateTruckCodeException()
        {
            var existingId = Guid.NewGuid();
            var otherId = Guid.NewGuid();
            var command = new UpdateTruckCommand(existingId, "TAKEN", "Truck", null, null);
            _repositoryMock
                .Setup(r => r.GetTruckByIdAsync(existingId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Truck(existingId, "OLD-CODE", "Truck", null));
            _repositoryMock
                .Setup(r => r.GetTruckByCodeAsync("TAKEN", It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Truck(otherId, "TAKEN", "Other Truck", null));
            var handler = new UpdateTruckCommandHandler(_repositoryMock.Object);

            var act = () => handler.Handle(command, CancellationToken.None);

            await act.Should().ThrowAsync<Trucks.Domain.Exceptions.DuplicateTruckCodeException>();
            _repositoryMock.Verify(r => r.UpdateTruckAsync(It.IsAny<Truck>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task UpdateTruckCommandHandler_SameCodeSameTruck_DoesNotThrow()
        {
            var id = Guid.NewGuid();
            var truck = new Truck(id, "SAME-CODE", "Truck", null);
            var command = new UpdateTruckCommand(id, "SAME-CODE", "Updated Name", null, null);
            _repositoryMock
                .Setup(r => r.GetTruckByIdAsync(id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(truck);
            _repositoryMock
                .Setup(r => r.GetTruckByCodeAsync("SAME-CODE", It.IsAny<CancellationToken>()))
                .ReturnsAsync(truck);
            _repositoryMock
                .Setup(r => r.UpdateTruckAsync(It.IsAny<Truck>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);
            var handler = new UpdateTruckCommandHandler(_repositoryMock.Object);

            var act = () => handler.Handle(command, CancellationToken.None);

            await act.Should().NotThrowAsync();
            _repositoryMock.Verify(r => r.UpdateTruckAsync(It.IsAny<Truck>(), It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
