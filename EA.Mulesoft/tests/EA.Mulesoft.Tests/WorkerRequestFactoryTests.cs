using System;
using System.Net.Http;
using EA.KeyVault;
using EA.Mulesoft.Configuration;
using EA.Mulesoft.Models;
using Moq;
using Xunit;

namespace EA.Mulesoft.Tests
{
    public class WorkerRequestFactoryTests
    {
        private readonly WorkerRequestFactory _testObject;
        private readonly Mock<IMulesoftConfigurationProvider> _mockOptionsProvider;
        private readonly Mock<IWorkerQueryStringHelper> _mockWorkerQueryStringHelper;
        private readonly Mock<ISecretsProvider> _mockSecretsProvider;
        private readonly Mock<IAuthorizationService> _mockAuthorizationService;

        public const string BASE_URL = "http://www.google.com";

        public WorkerRequestFactoryTests()
        {
            var baseUrlKey = "whatever";

            _mockOptionsProvider = new Mock<IMulesoftConfigurationProvider>();
            _mockWorkerQueryStringHelper = new Mock<IWorkerQueryStringHelper>();
            _mockSecretsProvider = new Mock<ISecretsProvider>();

            _mockSecretsProvider.Setup(x => x.GetSecretAsync(baseUrlKey)).ReturnsAsync(BASE_URL);
            _mockOptionsProvider.Setup(x => x.GetConfiguredMulesoftOptions())
                .Returns(new MulesoftOptions { BaseUrlKey = baseUrlKey });
            _mockWorkerQueryStringHelper.Setup(x => x.ConvertOptionsToQueryString(It.IsAny<WorkerRequestOptions>(), 0, 0))
                .Returns("param1=value&param2=value");

            _mockAuthorizationService = new Mock<IAuthorizationService>();
            _mockAuthorizationService.Setup(x => x.GetTokenAsync()).ReturnsAsync("bearerToken");

            _testObject = new WorkerRequestFactory(_mockWorkerQueryStringHelper.Object, _mockOptionsProvider.Object, _mockSecretsProvider.Object, _mockAuthorizationService.Object);
        }

        [Fact]
        public void CreateRequest_Creates_HttpRequestMessage()
        {
            var actual = _testObject.CreateRequest(HttpMethod.Get, BASE_URL);

            Assert.Equal(BASE_URL, actual.RequestUri.OriginalString);
            Assert.Equal(HttpMethod.Get, actual.Method);
            Assert.Equal("bearerToken", actual.Headers.Authorization.Parameter);
        }

        [Fact]
        public void CreateGetWorkersRequest_Creates_HttpRequestMessage()
        {
            var expectedUri = new Uri($"{BASE_URL}/v1/person/workers?param1=value&param2=value");
            var options = new WorkerRequestOptions();

            var actual = _testObject.CreateGetWorkersRequest(options);

            _mockOptionsProvider.Verify(x => x.GetConfiguredMulesoftOptions(), Times.Once);
            _mockWorkerQueryStringHelper.Verify(x => x.ConvertOptionsToQueryString(options, 0, 0), Times.Once);
            _mockWorkerQueryStringHelper.Verify(x => x.ConvertOptionsToQueryString(It.IsAny<WorkerRequestOptions>(), 0, 0), Times.Once);
            _mockAuthorizationService.Verify(x => x.GetTokenAsync(), Times.Once);

            Assert.Equal(expectedUri, actual.RequestUri);
            Assert.Equal(HttpMethod.Get, actual.Method);
            Assert.Equal("bearerToken", actual.Headers.Authorization.Parameter);
        }
    }
}