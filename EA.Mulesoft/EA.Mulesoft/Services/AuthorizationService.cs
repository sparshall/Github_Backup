using System;
using System.Threading.Tasks;

namespace EA.Mulesoft
{
    public interface IAuthorizationService
    {
        Task<string> GetTokenAsync();

        [Obsolete("Credentials aren't specific to endpoints. Use GetTokenAsync to authorize instead.", false)]
        Task<string> GetTokenForSupplierAsync();

        [Obsolete("Credentials aren't specific to endpoints. Use GetTokenAsync to authorize instead.", false)]
        Task<string> GetTokenForWorkerAsync();
    }

    public sealed class AuthorizationService
        : BaseService<IAuthorizationService>, IAuthorizationService
    {
        public const string KEY_TOKEN = "Mulesoft.Token";

        private readonly IMemoryCacheWrapper _cacheWrapper;
        private readonly ITokenFactory _tokenFactory;

        public AuthorizationService(ILoggerWrapper<IAuthorizationService> logger, IMemoryCacheWrapper cacheWrapper, ITokenFactory tokenFactory)
            : base(logger)
        {
            _cacheWrapper = cacheWrapper;
            _tokenFactory = tokenFactory;
        }

        public async Task<string> GetTokenAsync()
        {
            var token = await _cacheWrapper.GetOrAddAsync(KEY_TOKEN,
                _tokenFactory.FetchToken);

            return token.AccessToken;
        }

        [Obsolete("Credentials aren't specific to endpoints. Use GetTokenAsync to authorize instead.", false)]
        public async Task<string> GetTokenForSupplierAsync()
        {
            var token = await _cacheWrapper.GetOrAddAsync(KEY_TOKEN,
                _tokenFactory.FetchToken);

            return token.AccessToken;
        }

        [Obsolete("Credentials aren't specific to endpoints. Use GetTokenAsync to authorize instead.", false)]
        public async Task<string> GetTokenForWorkerAsync()
        {
            var token = await _cacheWrapper.GetOrAddAsync(KEY_TOKEN,
                _tokenFactory.FetchToken);

            return token.AccessToken;
        }
    }
}
