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
    public class SupplierHttpServiceTests : BaseTestSetup<Supplier>
    {
        private readonly SupplierHttpService _testObject;
        private readonly Mock<ISupplierRequestFactory> _mockRequestFactory;
        private readonly Mock<IHttpClientWrapper> _mockHttpClientWrapper;

        public SupplierHttpServiceTests()
        {
            var correlationIdManager = new CorrelationIdManager
            {
                CorrelationId = Guid.NewGuid().ToString()
            };

            _mockRequestFactory = new Mock<ISupplierRequestFactory>();
            _mockHttpClientWrapper = new Mock<IHttpClientWrapper>();

            _testObject = new SupplierHttpService(_mockRequestFactory.Object, _mockHttpClientWrapper.Object, SetupLoggerWrapper<IHttpService>().Object, SetupConfigurationProvider(), correlationIdManager);
            _mockHttpClientWrapper.Setup(x => x.SendAsync(It.IsAny<HttpRequestMessage>())).ReturnsAsync(new HttpResponseMessage
            {
                Content = new StringContent(@"{
                  ""meta"": {
                    ""TotalRecords"": 9
                  },
                  ""suppliers"": []
                }")
            });
        }

        [Fact]
        public async Task GetAllSuppliersAsync_Returns_HttpResponse()
        {
            var options = new SupplierRequestOptions();
            var request = SetupRequestmessage(URL);

            _mockRequestFactory.Setup(x => x.CreateGetSuppliersRequest(options)).Returns(request);

            await _testObject.GetAllSuppliersAsync(options);

            _mockRequestFactory.Verify(x => x.CreateGetSuppliersRequest(options), Times.Once);
            _mockRequestFactory.Verify(x => x.CreateGetSuppliersRequest(It.IsAny<SupplierRequestOptions>()), Times.Once);
            _mockHttpClientWrapper.Verify(x => x.SendAsync(request), Times.Once);
            _mockHttpClientWrapper.Verify(x => x.SendAsync(It.IsAny<HttpRequestMessage>()), Times.Once);
        }

        [Fact]
        public async Task GetAllSuppliersAsync_Serializes_Result()
        {
            var options = new SupplierRequestOptions();
            var request = SetupRequestmessage(URL);

            _mockRequestFactory.Setup(x => x.CreateGetSuppliersRequest(options)).Returns(request);
            var httpResponseMessage = new HttpResponseMessage
            {
                Content = new StringContent(@"{
                  ""meta"": {
                    ""TotalRecords"": 9
                  },
                  ""suppliers"": []
                }")
            };
            _mockHttpClientWrapper.Setup(x => x.SendAsync(request)).ReturnsAsync(httpResponseMessage);

            var actual = await _testObject.GetAllSuppliersAsync(options);

            Assert.Empty(actual.Data);
            Assert.Equal(9, actual.Meta.TotalRecords);
        }

        [Fact]
        public async Task GetAllSuppliersAsync_Throws_Exception_When_Non_200()
        {
            var options = new SupplierRequestOptions();
            var request = SetupRequestmessage(URL);

            _mockRequestFactory.Setup(x => x.CreateGetSuppliersRequest(options)).Returns(request);
            _mockHttpClientWrapper.Setup(x => x.SendAsync(request)).ReturnsAsync(SetupResponseMessage(HttpStatusCode.BadRequest));

            await Assert.ThrowsAsync<Exception>(() => _testObject.GetAllSuppliersAsync(options));
        }

        [Fact]
        public async Task GetSupplierByIdAsync_Returns_HttpResponse()
        {
            var id = "some supplier";
            var request = SetupRequestmessage(URL);

            _mockRequestFactory.Setup(x => x.CreateGetSupplierByIdRequest(id)).Returns(request);

            await _testObject.GetSupplierByIdAsync(id);

            _mockRequestFactory.Verify(x => x.CreateGetSupplierByIdRequest(id), Times.Once);
            _mockRequestFactory.Verify(x => x.CreateGetSupplierByIdRequest(It.IsAny<string>()), Times.Once);
            _mockHttpClientWrapper.Verify(x => x.SendAsync(request), Times.Once);
            _mockHttpClientWrapper.Verify(x => x.SendAsync(It.IsAny<HttpRequestMessage>()), Times.Once);
        }

        [Fact]
        public async Task GetSupplierByIdAsync_Serializes_Result()
        {
            var id = "some supplier";
            var request = SetupRequestmessage(URL);

            _mockRequestFactory.Setup(x => x.CreateGetSupplierByIdRequest(id)).Returns(request);
            var httpResponseMessage = new HttpResponseMessage
            {
                Content = new StringContent(@"{
                  ""supplier"": {
                    ""Supplier_id"": 9
                  }
                }")
            };
            _mockHttpClientWrapper.Setup(x => x.SendAsync(request)).ReturnsAsync(httpResponseMessage);

            var actual = await _testObject.GetSupplierByIdAsync(id);

            Assert.Equal("9", actual.Supplier.SupplierId);
        }

        [Fact]
        public async Task GetSupplierByIdAsync_Throws_Exception_When_Non_200()
        {
            var id = "some id";
            var request = SetupRequestmessage(URL);

            _mockRequestFactory.Setup(x => x.CreateGetSupplierByIdRequest(id)).Returns(request);
            var httpResponseMessage = new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.BadRequest
            };
            _mockHttpClientWrapper.Setup(x => x.SendAsync(request)).ReturnsAsync(httpResponseMessage);

            await Assert.ThrowsAsync<Exception>(() => _testObject.GetSupplierByIdAsync(id));
        }
    }
}