using ZiggyCreatures.Caching.Fusion;

public class FusionCacheService
{
    private readonly IFusionCache _cache;
    private readonly FakeDatabase _db;
    private readonly ILogger<FusionCacheService> _logger;

    public FusionCacheService(
        IFusionCache cache,
        FakeDatabase db,
        ILogger<FusionCacheService> logger)
    {
        _cache = cache;
        _db = db;
        _logger = logger;
    }

    public async Task<string> GetDataAsync()
    {
        _logger.LogInformation("FusionCache request received");

        return await _cache.GetOrSetAsync(
            "fusion:data",
            async _ =>
            {
                _logger.LogWarning("❌ Fusion MISS → calling DB (only one thread)");
                return await _db.LoadAsync();
            },
            options => options
                .SetDuration(TimeSpan.FromSeconds(10))
                .SetFailSafe(true, TimeSpan.FromMinutes(5))
        );
    }
    public ValueTask<string> GetFileContentAsync(string path)
    {
        return _cache.GetOrSetAsync(
            $"file:{path}",
            async _ =>
            {
                _logger.LogWarning("FusionCache MISS → reading file");
                return await _db.ReadFileAsync(path);
            },
            options => options
                .SetDuration(TimeSpan.FromMinutes(1))
                .SetFailSafe(true, TimeSpan.FromHours(1))
        );
    }
}
