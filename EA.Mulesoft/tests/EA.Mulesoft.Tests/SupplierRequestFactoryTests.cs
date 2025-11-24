using System;
using System.Net.Http;
using EA.KeyVault;
using EA.Mulesoft.Configuration;
using EA.Mulesoft.Models;
using Moq;
using Xunit;

namespace EA.Mulesoft.Tests
{
    public class SupplierRequestFactoryTests
    {
        private readonly SupplierRequestFactory _testObject;
        private readonly Mock<IMulesoftConfigurationProvider> _mockOptionsProvider;
        private readonly Mock<ISupplierQueryStringHelper> _mockSupplierQueryStringHelper;
        private readonly Mock<ISecretsProvider> _mockSecretsProvider;
        private readonly Mock<IAuthorizationService> _mockAuthorizationService;

        public const string BASE_URL = "http://www.google.com";
        public const string BASE_URL_KEY = "baseUrlKey";

        public SupplierRequestFactoryTests()
        {
            _mockOptionsProvider = new Mock<IMulesoftConfigurationProvider>();
            _mockSupplierQueryStringHelper = new Mock<ISupplierQueryStringHelper>();
            _mockSecretsProvider = new Mock<ISecretsProvider>();
            _mockAuthorizationService = new Mock<IAuthorizationService>();

            _mockSecretsProvider.Setup(x => x.GetSecretAsync(BASE_URL_KEY)).ReturnsAsync(BASE_URL);
            _mockOptionsProvider.Setup(x => x.GetConfiguredMulesoftOptions())
                .Returns(new MulesoftOptions { BaseUrlKey = BASE_URL_KEY });
            _mockSupplierQueryStringHelper.Setup(x => x.ConvertOptionsToQueryString(It.IsAny<SupplierRequestOptions>()))
                .Returns("param1=value&param2=value");
            _mockAuthorizationService.Setup(x => x.GetTokenAsync()).ReturnsAsync("bearerToken");

            _testObject = new SupplierRequestFactory(_mockSupplierQueryStringHelper.Object, _mockOptionsProvider.Object, _mockSecretsProvider.Object, _mockAuthorizationService.Object);
        }

        [Fact]
        public void CreateGetSuppliersRequest_Creates_HttpRequestMessage()
        {
            var expectedUri = new Uri($"{BASE_URL}/v1/supplier/suppliers?param1=value&param2=value");
            var options = new SupplierRequestOptions();

            var actual = _testObject.CreateGetSuppliersRequest(options);

            _mockOptionsProvider.Verify(x => x.GetConfiguredMulesoftOptions(), Times.Once);
            _mockSupplierQueryStringHelper.Verify(x => x.ConvertOptionsToQueryString(options), Times.Once);
            _mockSupplierQueryStringHelper.Verify(x => x.ConvertOptionsToQueryString(It.IsAny<SupplierRequestOptions>()), Times.Once);
            _mockSecretsProvider.Verify(x => x.GetSecretAsync(BASE_URL_KEY), Times.Once);
            _mockSecretsProvider.Verify(x => x.GetSecretAsync(It.IsAny<string>()), Times.Once);
            _mockAuthorizationService.Verify(x => x.GetTokenAsync(), Times.Once);

            Assert.Equal(expectedUri, actual.RequestUri);
            Assert.Equal(HttpMethod.Get, actual.Method);
            Assert.Equal("bearerToken", actual.Headers.Authorization.Parameter);
        }

        [Fact]
        public void CreateGetSupplierByIdRequest_Creates_HttpRequestMessage()
        {
            var id = "12345";
            var bearerToken = "bearerToken";
            var expectedUri = new Uri("http://www.google.com/v1/supplier/suppliers/12345");

            var actual = _testObject.CreateGetSupplierByIdRequest(id);

            _mockOptionsProvider.Verify(x => x.GetConfiguredMulesoftOptions(), Times.Once);
            _mockSecretsProvider.Verify(x => x.GetSecretAsync(BASE_URL_KEY), Times.Once);
            _mockSecretsProvider.Verify(x => x.GetSecretAsync(It.IsAny<string>()), Times.Once);
            _mockAuthorizationService.Verify(x => x.GetTokenAsync(), Times.Once);

            Assert.Equal(expectedUri, actual.RequestUri);
            Assert.Equal(HttpMethod.Get, actual.Method);
            Assert.Equal(bearerToken, actual.Headers.Authorization.Parameter);
        }
    }
}
