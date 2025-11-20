using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/demo")]
public class DemoController : ControllerBase
{
    private readonly MemoryCacheService _memoryService;
    private readonly FusionCacheService _fusionService;

    public DemoController(
        MemoryCacheService memoryService,
        FusionCacheService fusionService)
    {
        _memoryService = memoryService;
        _fusionService = fusionService;
    }

    [HttpGet("memory-test")]
    public async Task<IActionResult> MemoryLoadTest()
    {
        var tasks = new List<Task<string>>();

        // 10 parallel calls
        for (int i = 0; i < 10; i++)
        {
            tasks.Add(_memoryService.GetDataAsync());
        }

        var results = await Task.WhenAll(tasks);

        return Ok(new
        {
            engine = "MemoryCache",
            count = results.Length,
            results
        });
    }

    [HttpGet("fusion-test")]
    public async Task<IActionResult> FusionLoadTest()
    {
        var tasks = new List<Task<string>>();

        // 10 parallel calls
        for (int i = 0; i < 10; i++)
        {
            tasks.Add(_fusionService.GetDataAsync());
        }

        var results = await Task.WhenAll(tasks);

        return Ok(new
        {
            engine = "FusionCache",
            count = results.Length,
            results
        });
    }
    [HttpGet("file")]
    public async Task<IActionResult> Fusion([FromQuery] string path)
    {
        var data = await _fusionService.GetFileContentAsync(path);
        return Ok(new { mode = "fusion-cache", data });
    }
}
