using System;
using System.Threading.Tasks;
using IdentityModel.Client;
using Microsoft.Extensions.Caching.Memory;

namespace EA.Mulesoft
{
    public interface IMemoryCacheWrapper
    {
        Task<TokenResponse> GetOrAddAsync(string cacheKey, Func<ICacheEntry, Task<TokenResponse>> tokenProvider);
    }

    public class MemoryCacheWrapper : IMemoryCacheWrapper
    {
        private readonly IMemoryCache _cache;

        public MemoryCacheWrapper(IMemoryCache cache)
        {
            _cache = cache;
        }

        public async Task<TokenResponse> GetOrAddAsync(string cacheKey, Func<ICacheEntry, Task<TokenResponse>> tokenProvider)
        {
            return await _cache.GetOrCreateAsync(cacheKey, tokenProvider);
        }
    }
}