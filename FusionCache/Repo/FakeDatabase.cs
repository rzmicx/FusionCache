public class FakeDatabase
{
    private readonly ILogger<FakeDatabase> _logger;

    public FakeDatabase(ILogger<FakeDatabase> logger)
    {
        _logger = logger;
    }

    public async Task<string> LoadAsync()
    {
        _logger.LogWarning("🔥 DB HIT !!! (Actual DB called)");
        await Task.Delay(2000); // simulasi delay
        return $"Data dari DB @ {DateTime.Now:HH:mm:ss.fff}";
    }
    public async Task<string> ReadFileAsync(string path)
    {
        if (!System.IO.File.Exists(path))
        {
            _logger.LogError("FILE NOT FOUND: {path}", path);
            throw new FileNotFoundException("File tidak ditemukan", path);
        }

        _logger.LogWarning("Reading file from: {path}", path);
        return await System.IO.File.ReadAllTextAsync(path);
    }
}
