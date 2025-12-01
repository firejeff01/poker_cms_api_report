using Microsoft.Extensions.Caching.Memory;

namespace Poker.CMS.Report.Api.Services
{
    public class CacheService
    {
        private readonly IMemoryCache _memoryCache;

        public CacheService(IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
        }

        public T GetOrSet<T>(string cacheKey, Func<T> getItemCallback, TimeSpan? absoluteExpirationRelativeToNow = null)
        {
            if (!_memoryCache.TryGetValue(cacheKey, out T cacheEntry))
            {
                cacheEntry = getItemCallback();

                var cacheEntryOptions = new MemoryCacheEntryOptions()
                    .SetSlidingExpiration(TimeSpan.FromMinutes(30));

                if (absoluteExpirationRelativeToNow.HasValue)
                {
                    cacheEntryOptions.SetAbsoluteExpiration(absoluteExpirationRelativeToNow.Value);
                }

                // Save data in cache
                _memoryCache.Set(cacheKey, cacheEntry, cacheEntryOptions);
            }

            return cacheEntry;
        }
    }
}
