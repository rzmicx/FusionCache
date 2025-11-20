using Microsoft.AspNetCore.Builder;

var builder = WebApplication.CreateBuilder(args);

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Cache engines
builder.Services.AddMemoryCache();
builder.Services.AddFusionCache();

// Services
builder.Services.AddSingleton<FakeDatabase>();
builder.Services.AddSingleton<MemoryCacheService>();
builder.Services.AddSingleton<FusionCacheService>();

// API Controller
builder.Services.AddControllers();

var app = builder.Build();

// Swagger middleware
app.UseSwagger();        // <-- JSON
app.UseSwaggerUI();      // <-- HTML UI

// Map controller routes
app.MapControllers();

app.Run();
