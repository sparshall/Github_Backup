using System;
using System.Threading.Tasks;
using IdentityModel.Client;
using Microsoft.Extensions.Caching.Memory;
using Moq;
using Xunit;

namespace EA.Mulesoft.Tests
{
    public class AuthorizationServiceTests
    {
        private readonly AuthorizationService _testObject;
        private readonly Mock<ILoggerWrapper<IAuthorizationService>> _mockLogger;
        private readonly Mock<IMemoryCacheWrapper> _mockLazyCacheWrapper;
        private readonly Mock<ITokenFactory> _mockAuthorizationHttpClient;

        public AuthorizationServiceTests()
        {
            _mockLazyCacheWrapper = new Mock<IMemoryCacheWrapper>();
            _mockLogger = new Mock<ILoggerWrapper<IAuthorizationService>>();
            _mockAuthorizationHttpClient = new Mock<ITokenFactory>();

            _testObject = new AuthorizationService(_mockLogger.Object, _mockLazyCacheWrapper.Object, _mockAuthorizationHttpClient.Object);
        }

        [Fact]
        public async Task GetTokenAsync_Calls_CacheWrapper()
        {
            _mockLazyCacheWrapper
                .Setup(x => x.GetOrAddAsync(It.IsAny<string>(), It.IsAny<Func<ICacheEntry, Task<TokenResponse>>>())).ReturnsAsync(new TokenResponse());

            await _testObject.GetTokenAsync(); //cant test actual return value because it is a get-only property

            _mockLazyCacheWrapper.Verify(x => x.GetOrAddAsync(AuthorizationService.KEY_TOKEN, _mockAuthorizationHttpClient.Object.FetchToken), Times.Once);
            _mockLazyCacheWrapper.Verify(x => x.GetOrAddAsync(It.IsAny<string>(), It.IsAny<Func<ICacheEntry, Task<TokenResponse>>>()), Times.Once);
        }
    }
}