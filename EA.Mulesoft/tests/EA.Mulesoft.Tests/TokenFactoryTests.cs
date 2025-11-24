using System;
using System.Threading.Tasks;
using EA.KeyVault;
using EA.Mulesoft.Configuration;
using IdentityModel.Client;
using Microsoft.Extensions.Caching.Memory;
using Moq;
using Xunit;

namespace EA.Mulesoft.Tests
{
    public class TokenFactoryTests
    {
        private readonly TokenFactory _testObject;
        private readonly Mock<IMulesoftConfigurationProvider> _mockOptionsProvider;
        private readonly Mock<IHttpClientWrapper> _mockClientHttpWrapper;
        private readonly Mock<ISecretsProvider> _mockSecretsProvider;
        private readonly Mock<ICacheEntry> _mockCacheEntry;

        private const string AUTHORITY = "XUnitAuthorityKey";
        private const string BASE_URL = "https://test.url";
        private const string CLIENT_ID = "XUnitClientIdKey";
        private const string SECRET = "XUnitSecretKey";

        public TokenFactoryTests()
        {
            _mockCacheEntry = new Mock<ICacheEntry>();
            _mockClientHttpWrapper = new Mock<IHttpClientWrapper>();
            _mockOptionsProvider = new Mock<IMulesoftConfigurationProvider>();
            _mockSecretsProvider = new Mock<ISecretsProvider>();

            _testObject = new TokenFactory(_mockClientHttpWrapper.Object, _mockOptionsProvider.Object, _mockSecretsProvider.Object);

            _mockOptionsProvider.Setup(x => x.GetConfiguredMulesoftOptions()).Returns(new MulesoftOptions
            {
                BaseUrlKey = BASE_URL,
                Authorization = new Authorization
                {
                    AuthorityKey = AUTHORITY,
                    ClientIdKey = CLIENT_ID,
                    SecretKey = SECRET
                }
            });
        }

        [Fact]
        public async Task FetchToken_Returns_ClientWrapper_Token_For_Supplier()
        {
            var expected = new TokenResponse();
            _mockCacheEntry.SetupSet(x => x.SlidingExpiration = It.IsAny<TimeSpan>()).Verifiable();

            _mockSecretsProvider.Setup(x => x.GetSecretAsync(AUTHORITY)).ReturnsAsync("http://www.google.com/");
            _mockSecretsProvider.Setup(x => x.GetSecretAsync(CLIENT_ID)).ReturnsAsync("clientId");
            _mockSecretsProvider.Setup(x => x.GetSecretAsync(SECRET)).ReturnsAsync("clientSecret");
            _mockClientHttpWrapper
                .Setup(x => x.RequestClientCredentialsTokenAsync(It.IsAny<ClientCredentialsTokenRequest>()))
                .ReturnsAsync(expected);

            var actual = await _testObject.FetchToken(_mockCacheEntry.Object);

            _mockSecretsProvider.Verify(x => x.GetSecretAsync(AUTHORITY), Times.Once);
            _mockSecretsProvider.Verify(x => x.GetSecretAsync(CLIENT_ID), Times.Once);
            _mockSecretsProvider.Verify(x => x.GetSecretAsync(SECRET), Times.Once);
            _mockSecretsProvider.Verify(x => x.GetSecretAsync(It.IsAny<string>()), Times.Exactly(3));

            _mockOptionsProvider.Verify(x => x.GetConfiguredMulesoftOptions(), Times.Exactly(2));
            _mockClientHttpWrapper.Verify(x => x.RequestClientCredentialsTokenAsync(
                It.Is<ClientCredentialsTokenRequest>(y =>
                    y.ClientId == "clientId" &&
                    y.ClientSecret == "clientSecret" &&
                    y.Address == "http://www.google.com/connect/token")));

            Assert.Same(expected, actual);
        }

        [Fact]
        public async Task FetchToken_Sets_Expiration_On_CacheEntry_For_Supplier()
        {
            _mockSecretsProvider.Setup(x => x.GetSecretAsync(AUTHORITY)).ReturnsAsync("http://www.google.com/");
            _mockSecretsProvider.Setup(x => x.GetSecretAsync(CLIENT_ID)).ReturnsAsync("clientId");
            _mockSecretsProvider.Setup(x => x.GetSecretAsync(SECRET)).ReturnsAsync("clientSecret");

            await _testObject.FetchToken(_mockCacheEntry.Object);

            _mockCacheEntry.VerifySet(x => x.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(180), Times.Once());
        }

        [Theory]
        [InlineData("http://www.google.com/")]
        [InlineData("http://www.google.com")]
        public async Task FetchToken_Ignores_Trailing_Slash_For_Supplier(string value)
        {
            _mockSecretsProvider.Setup(x => x.GetSecretAsync(AUTHORITY)).ReturnsAsync(value);
            _mockSecretsProvider.Setup(x => x.GetSecretAsync(CLIENT_ID)).ReturnsAsync("clientId");
            _mockSecretsProvider.Setup(x => x.GetSecretAsync(SECRET)).ReturnsAsync("clientSecret");

            await _testObject.FetchToken(_mockCacheEntry.Object);

            _mockClientHttpWrapper.Verify(x => x.RequestClientCredentialsTokenAsync(
                It.Is<ClientCredentialsTokenRequest>(y =>
                    y.Address == "http://www.google.com/connect/token")));
        }

        [Fact]
        public async Task FetchToken_Returns_ClientWrapper_Token_For_Worker()
        {
            var expected = new TokenResponse();
            _mockCacheEntry.SetupSet(x => x.SlidingExpiration = It.IsAny<TimeSpan>()).Verifiable();

            _mockSecretsProvider.Setup(x => x.GetSecretAsync(AUTHORITY)).ReturnsAsync("http://www.google.com/");
            _mockSecretsProvider.Setup(x => x.GetSecretAsync(CLIENT_ID)).ReturnsAsync("clientId");
            _mockSecretsProvider.Setup(x => x.GetSecretAsync(SECRET)).ReturnsAsync("clientSecret");
            _mockClientHttpWrapper
                .Setup(x => x.RequestClientCredentialsTokenAsync(It.IsAny<ClientCredentialsTokenRequest>()))
                .ReturnsAsync(expected);

            var actual = await _testObject.FetchToken(_mockCacheEntry.Object);

            _mockSecretsProvider.Verify(x => x.GetSecretAsync(AUTHORITY), Times.Once);
            _mockSecretsProvider.Verify(x => x.GetSecretAsync(CLIENT_ID), Times.Once);
            _mockSecretsProvider.Verify(x => x.GetSecretAsync(SECRET), Times.Once);
            _mockSecretsProvider.Verify(x => x.GetSecretAsync(It.IsAny<string>()), Times.Exactly(3));

            _mockOptionsProvider.Verify(x => x.GetConfiguredMulesoftOptions(), Times.Exactly(2));
            _mockClientHttpWrapper.Verify(x => x.RequestClientCredentialsTokenAsync(
                It.Is<ClientCredentialsTokenRequest>(y =>
                    y.ClientId == "clientId" &&
                    y.ClientSecret == "clientSecret" &&
                    y.Address == "http://www.google.com/connect/token")));

            Assert.Same(expected, actual);
        }

        [Fact]
        public async Task FetchToken_Sets_Expiration_On_CacheEntry_For_Worker()
        {
            _mockSecretsProvider.Setup(x => x.GetSecretAsync(AUTHORITY)).ReturnsAsync("authority");

            await _testObject.FetchToken(_mockCacheEntry.Object);

            _mockCacheEntry.VerifySet(x => x.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(180), Times.Once());
        }

        [Theory]
        [InlineData("http://www.google.com/")]
        [InlineData("http://www.google.com")]
        public async Task FetchToken_Ignores_Trailing_Slash_For_Worker(string value)
        {
            _mockSecretsProvider.Setup(x => x.GetSecretAsync(AUTHORITY)).ReturnsAsync(value);

            await _testObject.FetchToken(_mockCacheEntry.Object);

            _mockClientHttpWrapper.Verify(x => x.RequestClientCredentialsTokenAsync(
                It.Is<ClientCredentialsTokenRequest>(y =>
                    y.Address == "http://www.google.com/connect/token")));
        }
    }
}