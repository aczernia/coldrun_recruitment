using FluentAssertions;
using Trucks.Domain;

namespace Trucks.UnitTests.Domain
{
    public class TruckTests
    {
        [Fact]
        public void Constructor_ValidArguments_CreatesTruck()
        {
            var id = Guid.NewGuid();

            var truck = new Truck(id, "ABC-123", "Truck One", "A description");

            truck.Id.Should().Be(id);
            truck.Code.Should().Be("ABC-123");
            truck.Name.Should().Be("Truck One");
            truck.Description.Should().Be("A description");
            truck.Status.Should().Be(TruckStatus.Loading);
        }

        [Fact]
        public void Constructor_NullDescription_CreatesTruckWithNullDescription()
        {
            var truck = new Truck(Guid.NewGuid(), "ABC-123", "Truck One", null);

            truck.Description.Should().BeNull();
        }

        [Fact]
        public void Constructor_EmptyId_ThrowsArgumentException()
        {
            var act = () => new Truck(Guid.Empty, "ABC-123", "Truck One", null);

            act.Should().Throw<ArgumentException>().WithParameterName("id");
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Constructor_NullOrWhitespaceCode_ThrowsArgumentException(string? code)
        {
            var act = () => new Truck(Guid.NewGuid(), code!, "Truck One", null);

            act.Should().Throw<ArgumentException>().WithParameterName("code");
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Constructor_NullOrWhitespaceName_ThrowsArgumentException(string? name)
        {
            var act = () => new Truck(Guid.NewGuid(), "ABC-123", name!, null);

            act.Should().Throw<ArgumentException>().WithParameterName("name");
        }

        [Fact]
        public void NewTruck_HasLoadingStatus()
        {
            var truck = new Truck(Guid.NewGuid(), "XYZ-999", "Heavy Hauler", null);

            truck.Status.Should().Be(TruckStatus.Loading);
        }
    }
}
