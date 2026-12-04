using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.RateLimiting;
using System.Threading.Tasks;
using KittyRef.Core.Api.Models;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using osu.NET;
using osu.NET.Models.Beatmaps;
using osu.NET.Models.Users;

namespace KittyRef.Core.Api
{
    /// <summary>
    /// osu! api connected to a cache to avoid sending same requests.
    /// </summary>
    public class CachedApi : IDisposable
    {
        private OsuApiClient api;
        private readonly ILogger<CachedApi> logger;

        private readonly RateLimiter limiter = new TokenBucketRateLimiter(new TokenBucketRateLimiterOptions
        {
            TokenLimit = 6,
            TokensPerPeriod = 1,
            ReplenishmentPeriod = TimeSpan.FromSeconds(1.2),
            QueueLimit = int.MaxValue,
            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
            AutoReplenishment = true
        });

        private readonly IMemoryCache cache;

        public CachedApi(OsuApiClient api, ILogger<CachedApi>? logger = null)
        {
            this.api = api;
            this.logger = logger ?? new NullLogger<CachedApi>();

            cache = new MemoryCache(new MemoryCacheOptions());
        }

        private readonly SemaphoreSlim usersGate = new(1, 1);

        public async Task<Dictionary<int, UserDto>> GetUsers(IEnumerable<int> userIds, CancellationToken ct)
        {
            var result = new Dictionary<int, UserDto>();
            var missing = new List<int>();

            foreach (int userId in userIds.Distinct())
            {
                if (cache.TryGetValue<UserDto?>($"users/{userId}", out UserDto? user) && user != null)
                    result[userId] = user;
                else
                    missing.Add(userId);
            }

            if (missing.Count == 0)
                return result;

            await usersGate.WaitAsync(ct);
            try
            {
                var stillMissing = new List<int>();

                foreach (int userId in missing)
                {
                    if (cache.TryGetValue<UserDto?>($"users/{userId}", out UserDto? user) && user != null)
                        result[userId] = user;
                    else
                        stillMissing.Add(userId);
                }

                foreach (int[] batchIds in stillMissing.Chunk(max_users_get_users_request))
                {
                    var apiBatchResults = await getUsersFromApi(batchIds, ct);
                    if (apiBatchResults == null) continue;

                    foreach (var user in apiBatchResults)
                    {
                        var userDto = user.FromOsuNet();
                        cache.Set<UserDto?>($"users/{user.Id}", userDto);
                        result[userDto.Id] = userDto;
                    }
                }

                return result;
            }
            finally
            {
                usersGate.Release();
            }
        }

        private readonly SemaphoreSlim beatmapsGate = new(1, 1);

        public async Task<Dictionary<int, BeatmapDto>> GetBeatmaps(IEnumerable<int> beatmapIds, CancellationToken ct)
        {
            var result = new Dictionary<int, BeatmapDto>();
            var missing = new List<int>();

            foreach (int beatmapId in beatmapIds.Distinct())
            {
                if (cache.TryGetValue<BeatmapDto?>($"beatmaps/{beatmapId}", out BeatmapDto? beatmap) && beatmap != null)
                    result[beatmapId] = beatmap;
                else
                    missing.Add(beatmapId);
            }

            if (missing.Count == 0)
                return result;

            await beatmapsGate.WaitAsync(ct);
            try
            {
                var stillMissing = new List<int>();

                foreach (int beatmapId in missing)
                {
                    if (cache.TryGetValue<BeatmapDto?>($"beatmaps/{beatmapId}", out BeatmapDto? beatmap) && beatmap != null)
                        result[beatmapId] = beatmap;
                    else
                        stillMissing.Add(beatmapId);
                }

                foreach (int[] batchIds in stillMissing.Chunk(max_beatmaps_get_beatmaps_request))
                {
                    var apiBatchResults = await getBeatmapsFromApi(batchIds, ct);
                    if (apiBatchResults == null) continue;

                    foreach (var beatmap in apiBatchResults)
                    {
                        var beatmapDto = beatmap.FromOsuNet();
                        cache.Set<BeatmapDto?>($"beatmaps/{beatmap.Id}", beatmapDto);
                        result[beatmapDto.Id] = beatmapDto;
                    }
                }

                return result;
            }
            finally
            {
                beatmapsGate.Release();
            }
        }

        private async Task<T> limited<T>(Func<Task<T>> call, CancellationToken ct)
        {
            using var lease = await limiter.AcquireAsync(1, ct);

            if (!lease.IsAcquired)
                throw new InvalidOperationException("Rate limit queue is full.");

            return await call();
        }

        private const int max_users_get_users_request = 50;
        private async Task<User[]?> getUsersFromApi(int[] userIds, CancellationToken ct)
        {
            Debug.Assert(userIds.Length <= max_users_get_users_request);

            var response = await limited(() => api.GetUsersAsync(userIds, false, cancellationToken: ct), ct);

            ct.ThrowIfCancellationRequested();

            if (response.IsFailure)
            {
                logger.LogWarning("An error occurred while fetching users data : {Error}", response.Error.ToString());
                return null;
            }

            return response.Value;
        }

        private const int max_beatmaps_get_beatmaps_request = 50;
        private async Task<BeatmapExtended[]?> getBeatmapsFromApi(int[] beatmapIds, CancellationToken ct)
        {
            Debug.Assert(beatmapIds.Length <= max_beatmaps_get_beatmaps_request);

            var response = await limited(() => api.GetBeatmapsAsync(beatmapIds, cancellationToken: ct), ct);

            ct.ThrowIfCancellationRequested();

            if (response.IsFailure)
            {
                logger.LogWarning("An error occurred while fetching beatmaps : {Error}", response.Error.ToString());
                return null;
            }

            return response.Value;
        }

        public void Dispose()
        {
            usersGate.Dispose();

            cache.Dispose();
            limiter.Dispose();

            GC.SuppressFinalize(this);
        }
    }
}
