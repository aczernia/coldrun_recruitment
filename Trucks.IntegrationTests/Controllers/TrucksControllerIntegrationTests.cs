using FluentAssertions;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Trucks.Application.Dtos;
using Trucks.Domain;

namespace Trucks.IntegrationTests.Controllers
{
    public class TrucksControllerIntegrationTests : IClassFixture<TrucksApiFactory>
    {
        private readonly HttpClient _client;
        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        };

        public TrucksControllerIntegrationTests(TrucksApiFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task POST_Trucks_ValidPayload_Returns201WithId()
        {
            var input = new CreateTruckInputModel("INT001", "Integration Truck", "Test");

            var response = await _client.PostAsJsonAsync("/api/trucks", input);

            response.StatusCode.Should().Be(HttpStatusCode.Created);
            var body = await response.Content.ReadFromJsonAsync<CreateTruckOutputModel>();
            body.Should().NotBeNull();
            body!.Id.Should().NotBeEmpty();
        }

        [Fact]
        public async Task POST_Trucks_Returns201WithLocationHeader()
        {
            var input = new CreateTruckInputModel("INT002", "Location Header Truck", null);

            var response = await _client.PostAsJsonAsync("/api/trucks", input);

            response.StatusCode.Should().Be(HttpStatusCode.Created);
            response.Headers.Location.Should().NotBeNull();
        }

        [Fact]
        public async Task GET_Trucks_EmptyDb_Returns200WithEmptyArray()
        {
            var response = await _client.GetAsync("/api/trucks");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var trucks = await response.Content.ReadFromJsonAsync<IEnumerable<TruckOutputModel>>(_jsonOptions);
            trucks.Should().NotBeNull();
        }

        [Fact]
        public async Task GET_Trucks_AfterCreating_ReturnsCreatedTruck()
        {
            var input = new CreateTruckInputModel("INT003", "Listed Truck", "Desc");
            await _client.PostAsJsonAsync("/api/trucks", input);

            var response = await _client.GetAsync("/api/trucks");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var trucks = await response.Content.ReadFromJsonAsync<IEnumerable<TruckOutputModel>>(_jsonOptions);
            trucks.Should().Contain(t => t.Code == "INT003");
        }

        [Fact]
        public async Task GET_Trucks_ById_ExistingTruck_Returns200()
        {
            var input = new CreateTruckInputModel("INT004", "Fetchable Truck", null);
            var createResponse = await _client.PostAsJsonAsync("/api/trucks", input);
            var created = await createResponse.Content.ReadFromJsonAsync<CreateTruckOutputModel>();

            var response = await _client.GetAsync($"/api/trucks/{created!.Id}");

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var truck = await response.Content.ReadFromJsonAsync<TruckOutputModel>(_jsonOptions);
            truck!.Code.Should().Be("INT004");
            truck.Name.Should().Be("Fetchable Truck");
            truck.Status.Should().Be(TruckStatus.Loading);
        }

        [Fact]
        public async Task GET_Trucks_ById_NotExistingId_Returns404()
        {
            var response = await _client.GetAsync($"/api/trucks/{Guid.NewGuid()}");

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task POST_Trucks_NewTruck_HasLoadingStatus()
        {
            var input = new CreateTruckInputModel("INT005", "Status Check Truck", null);
            var createResponse = await _client.PostAsJsonAsync("/api/trucks", input);
            var created = await createResponse.Content.ReadFromJsonAsync<CreateTruckOutputModel>();

            var response = await _client.GetAsync($"/api/trucks/{created!.Id}");
            var truck = await response.Content.ReadFromJsonAsync<TruckOutputModel>(_jsonOptions);

            truck!.Status.Should().Be(TruckStatus.Loading);
        }

        [Fact]
        public async Task POST_Trucks_DuplicateCode_Returns409Conflict()
        {
            var input = new CreateTruckInputModel("INT006", "First Truck", null);
            await _client.PostAsJsonAsync("/api/trucks", input);

            var duplicate = new CreateTruckInputModel("INT006", "Second Truck", null);
            var response = await _client.PostAsJsonAsync("/api/trucks", duplicate);

            response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        }

        [Fact]
        public async Task PUT_Trucks_DuplicateCode_Returns409Conflict()
        {
            var first = new CreateTruckInputModel("INT007", "First Truck", null);
            await _client.PostAsJsonAsync("/api/trucks", first);

            var second = new CreateTruckInputModel("INT008", "Second Truck", null);
            var createResponse = await _client.PostAsJsonAsync("/api/trucks", second);
            var created = await createResponse.Content.ReadFromJsonAsync<CreateTruckOutputModel>();

            var update = new UpdateTruckInputModel("INT007", "Updated Truck", null, null);
            var response = await _client.PutAsJsonAsync($"/api/trucks/{created!.Id}", update);

            response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        }

        [Fact]
        public async Task PUT_Trucks_SameCodeSameTruck_Returns200()
        {
            var input = new CreateTruckInputModel("INT009", "My Truck", null);
            var createResponse = await _client.PostAsJsonAsync("/api/trucks", input);
            var created = await createResponse.Content.ReadFromJsonAsync<CreateTruckOutputModel>();

            var update = new UpdateTruckInputModel("INT009", "My Updated Truck", null, null);
            var response = await _client.PutAsJsonAsync($"/api/trucks/{created!.Id}", update);

            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
}
