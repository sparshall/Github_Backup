using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;

namespace EA.Maximo.Wrappers
{
    public interface IMemoryCacheWrapper
    {
        Task<string> GetOrAddAsync(string cacheKey, Func<ICacheEntry, Task<string>> tokenProvider);
    }

    public class MemoryCacheWrapper : IMemoryCacheWrapper
    {
        private readonly IMemoryCache _cache;

        public MemoryCacheWrapper(IMemoryCache cache)
        {
            _cache = cache;
        }

        public async Task<string> GetOrAddAsync(string cacheKey, Func<ICacheEntry, Task<string>> tokenProvider)
        {
            return await _cache.GetOrCreateAsync(cacheKey, tokenProvider);
        }
    }
}
