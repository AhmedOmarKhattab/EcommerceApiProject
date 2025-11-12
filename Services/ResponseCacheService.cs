
using GraduationProject.IServices;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace GraduationProject.Services
{
        public class ResponseCacheService : IResponseCacheService
        {
            private readonly IMemoryCache _memoryCache;

            public ResponseCacheService(IMemoryCache memoryCache)
            {
                _memoryCache = memoryCache;
            }

            public Task CacheResponseAsync(string cacheKey, object response, TimeSpan timeSpan)
            {
                if (response == null)
                    return Task.CompletedTask;

                var options = new JsonSerializerOptions()
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };

                var serialized = JsonSerializer.Serialize(response, options);

                // Store in in-memory cache with expiration
                _memoryCache.Set(cacheKey, serialized, timeSpan);

                return Task.CompletedTask;
            }

            public Task<string> GetCacheResponseAsync(string cacheKey)
            {
                if (_memoryCache.TryGetValue(cacheKey, out string cachedResponse))
                {
                    return Task.FromResult(cachedResponse);
                }

                return Task.FromResult<string>(null);
            }
        }
    }


