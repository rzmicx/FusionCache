using Microsoft.Extensions.Caching.Memory;

public class MemoryCacheService
{
    private readonly IMemoryCache _cache;
    private readonly FakeDatabase _db;
    private readonly ILogger<MemoryCacheService> _logger;

    private const string CacheKey = "memory:data";

    public MemoryCacheService(
        IMemoryCache cache,
        FakeDatabase db,
        ILogger<MemoryCacheService> logger)
    {
        _cache = cache;
        _db = db;
        _logger = logger;
    }

    public async Task<string> GetDataAsync()
    {
        if (_cache.TryGetValue(CacheKey, out string cachedValue))
        {
            _logger.LogInformation("✔ MemoryCache HIT");
            return cachedValue;
        }

        _logger.LogWarning("❌ MemoryCache MISS → calling DB…");

        // ❌ Race Condition → semua request paralel masuk DB
        var data = await _db.LoadAsync();

        _cache.Set(CacheKey, data, TimeSpan.FromSeconds(10));

        return data;
    }
}
