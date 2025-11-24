using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using EA.Mulesoft.Models;
using EA.Mulesoft.Models.Domain;
using Moq;
using Xunit;

namespace EA.Mulesoft.Tests
{
    public class WorkerHttpServiceTests : BaseTestSetup<Worker>
    {
        private readonly WorkerHttpService _testObject;
        private readonly Mock<IWorkerRequestFactory> _mockRequestFactory;
        private readonly Mock<IHttpClientWrapper> _mockHttpClientWrapper;
        private readonly Mock<ILoggerWrapper<IHttpService>> _mockLoggerWrapper;

        public WorkerHttpServiceTests()
        {
            var correlationIdManager = new CorrelationIdManager
            {
                CorrelationId = Guid.NewGuid().ToString()
            };

            _mockRequestFactory = new Mock<IWorkerRequestFactory>();
            _mockHttpClientWrapper = new Mock<IHttpClientWrapper>();
            _mockLoggerWrapper = new Mock<ILoggerWrapper<IHttpService>>();

            _testObject = new WorkerHttpService(_mockRequestFactory.Object, _mockHttpClientWrapper.Object, _mockLoggerWrapper.Object, SetupConfigurationProvider(0), correlationIdManager);
            _mockHttpClientWrapper.Setup(x => x.SendAsync(It.IsAny<HttpRequestMessage>())).ReturnsAsync(new HttpResponseMessage
            {
                Content = new StringContent(@"{
                  ""meta"": {
                    ""TotalRecords"": 9
                  },
                  ""workers"": []
                }")
            });
        }

        [Fact]
        public async Task GetAllWorkersAsync_Returns_HttpResponse()
        {
            var mockRequest = new HttpRequestMessage();
            mockRequest.Headers.Add("Authorization", "Bearer ABC123");
            _mockRequestFactory.Setup(x => x.CreateGetWorkersRequest(It.IsAny<WorkerRequestOptions>(), 0, 0)).Returns(mockRequest);

            var options = new WorkerRequestOptions();

            await _testObject.GetAllWorkersAsync(options);

            _mockRequestFactory.Verify(x => x.CreateGetWorkersRequest(options, 0, 0), Times.Once);
            _mockRequestFactory.Verify(x => x.CreateGetWorkersRequest(It.IsAny<WorkerRequestOptions>(), 0, 0), Times.Once);
            _mockHttpClientWrapper.Verify(x => x.SendAsync(mockRequest), Times.Once);
            _mockHttpClientWrapper.Verify(x => x.SendAsync(It.IsAny<HttpRequestMessage>()), Times.Once);
        }

        [Fact]
        public async Task GetAllWorkersAsync_Serializes_Result()
        {
            var options = new WorkerRequestOptions();
            var request = new HttpRequestMessage();
            request.Headers.Add("Authorization", "Bearer ABC123");

            _mockRequestFactory.Setup(x => x.CreateGetWorkersRequest(options, 0, 0)).Returns(request);
            var httpResponseMessage = new HttpResponseMessage
            {
                Content = new StringContent(@"{
                  ""meta"": {
                    ""TotalRecords"": 9
                  },
                  ""workers"": []
                }")
            };
            _mockHttpClientWrapper.Setup(x => x.SendAsync(request)).ReturnsAsync(httpResponseMessage);

            var actual = await _testObject.GetAllWorkersAsync(options);

            Assert.Empty(actual.Data);
            Assert.Equal(9, actual.Meta.TotalRecords);
        }

        [Fact]
        public async Task GetAllWorkersAsync_Throws_Exception_When_Non_200()
        {
            var options = new WorkerRequestOptions();
            var request = SetupRequestmessage(URL);
            request.Headers.Add("Authorization", "Bearer ABC123");

            _mockRequestFactory.Setup(x => x.CreateGetWorkersRequest(options, 0, 0)).Returns(request);
            _mockHttpClientWrapper.Setup(x => x.SendAsync(request)).ReturnsAsync(SetupResponseMessage(HttpStatusCode.BadRequest));

            await Assert.ThrowsAsync<Exception>(() => _testObject.GetAllWorkersAsync(options));
        }

        [Fact]
        public async Task GetWorkersFromUrlAsync_Retries_On_429()
        {
            var options = new WorkerRequestOptions();
            var request = SetupRequestmessage(URL);
            request.Headers.Add("Authorization", "Bearer ABC123");

            _mockRequestFactory.Setup(x => x.CreateGetWorkersRequest(options, 0, 0)).Returns(request);
            _mockHttpClientWrapper.Setup(x => x.SendAsync(request)).ReturnsAsync(SetupResponseMessage(HttpStatusCode.TooManyRequests));

            await Assert.ThrowsAsync<Exception>(() => _testObject.GetAllWorkersAsync(options));

            _mockHttpClientWrapper.Verify(x => x.SendAsync(request), Times.Once);
        }
    }
}
