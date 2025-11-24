using archtowdloc.Data;
using archtowdloc.IntegrationTests.Fixtures;
using IdentityServer4.Models;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Threading.Tasks;

namespace archtowdloc.IntegrationTests.Controllers
{
    public class SmokeTests : IClassFixture<CustomWebAppFactory<Program>>, IDisposable
    {
        private readonly CustomWebAppFactory<Program> _factory;
        private readonly HttpClient _client;

        public SmokeTests(CustomWebAppFactory<Program> factory)
        {
            _factory = factory;
            _client = _factory.CreateClient();
        }

        //1. Welcome success
        [Fact]
        public async Task GetWelcome_Root_Valid_SuccessStatusCode()
        {
            var response = await _client.GetAsync("/");

            Assert.NotNull(response);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        // 2. Health endpoint, returns unauthorized but does reveal it's live
        [Fact]
        public async Task GetDRA1Status_Success()
        {
            var response = await _client.GetAsync("api/DRA1/Status");

            Assert.NotNull(response);
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        // 3. Unauthorized status call
        [Fact]
        public async Task GetDRA1Status_Returns_401Unauthorized_When_Not_Sending_A_Token()
        {
            var response = await _client.GetAsync("api/DRA1/Status");

            Assert.NotNull(response);
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        // 4. Unauthorized run task call
        [Fact]
        public async Task PostDRA1Run_403Unauthorized_When_Using_Read_Only_Token()
        {
            var response = await _client.PostAsync("api/DRA1/runtask", null);

            Assert.NotNull(response);
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        // 5. Get DRA Help 
        [Fact]
        public async Task GetDRA1Help_Success()
        {
            var response = await _client.GetAsync("api/DRA1/Help");

            Assert.NotNull(response);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task TestInMemoryDB() 
        {
            int temp;
            // Arrange
            using (var scope = _factory.Services.CreateScope())
            {
                var scopedServices = scope.ServiceProvider;
                var db = scopedServices.GetRequiredService<IntDbContext>();

                temp = db.EndpointRunDates.Count();
            }

            Assert.Equal(0, temp);
        }

        public void Dispose()
        {

        }
    }
}