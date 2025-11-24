//using System.Net.Http;
//using System.Threading.Tasks;
//using EA.Maximo.Factories;
//using EA.Maximo.Services;
//using EA.Maximo.Wrappers;
//using Microsoft.Extensions.Caching.Memory;
//using Moq;
//using Xunit;

//namespace EA.Maximo.Tests
//{
//    public class AuthorizationServiceTests
//        : BaseTestSetup<HttpResponseMessage>
//    {
//        private readonly IAuthorizationService _testObject;
//        private readonly Mock<ILoggerWrapper<IAuthorizationService>> _mockLogger;
//        private readonly Mock<IMemoryCacheWrapper> _mockMemoryCacheWrapper;
//        private readonly Mock<ITokenFactory> _mockTokenFactory;

//        public AuthorizationServiceTests()
//        {
//            _mockLogger = new Mock<ILoggerWrapper<IAuthorizationService>>();
//            _mockMemoryCacheWrapper = new Mock<IMemoryCacheWrapper>();

//            _mockTokenFactory = new Mock<ITokenFactory>();
//            _mockTokenFactory.Setup(_ => _.FetchToken(It.IsAny<ICacheEntry>())).ReturnsAsync("mocktoken");
//            _mockMemoryCacheWrapper.Setup(_ => _.GetOrAddAsync(It.IsAny<string>(), _mockTokenFactory.Object.FetchToken)).ReturnsAsync("mocktoken");

//            _testObject = new AuthorizationService(_mockLogger.Object, _mockMemoryCacheWrapper.Object, _mockTokenFactory.Object);
//        }

//        [Fact]
//        public async Task GetTokenAsync_Succeeds()
//        {
//            var token = await _testObject.GetTokenAsync();

//            Assert.NotNull(token);
//        }
//    }
//}
