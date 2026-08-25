using MySql.Data.MySqlClient;
using quantiva.framework.repository;
using subscriptions.api.Repository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddScoped<PlanRepository>();
builder.Services.AddScoped<ProductRepository>();

builder.Services.AddRepository(
    builder.Configuration,
    RepositoryConfig.DatabaseType.MariaDB,
    RepositoryConfig.ConnectionStringSource.EnvironmentVariable,
    useUnitOfWork: true  // Cambiar a false para usar conexión directa sin UoW
);

var app = builder.Build();

// Pre-calentar el pool de conexiones MySQL en paralelo antes de aceptar requests.
// Sin MinimumPoolSize, cada OpenAsync() es un handshake TCP independiente.
// Al hacerlos en paralelo con Task.WhenAll, 5 conexiones tardan ~115ms en vez de 5×115ms.
var cs = Environment.GetEnvironmentVariable("DB_REPOSITORY_CONNECTION")!;
await WarmUpPoolAsync(cs, poolSize: 5);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
    {
        var forecast = Enumerable.Range(1, 5).Select(index =>
                new WeatherForecast
                (
                    DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                    Random.Shared.Next(-20, 55),
                    summaries[Random.Shared.Next(summaries.Length)]
                ))
            .ToArray();
        return forecast;
    })
    .WithName("GetWeatherForecast");
app.MapControllers();
app.Run();

/// <summary>Abre conexiones en paralelo para poblar el pool sin bloquear el startup.</summary>
async Task WarmUpPoolAsync(string connectionString, int poolSize)
{
    var tasks = new Task[poolSize];
    for (var i = 0; i < poolSize; i++)
    {
        tasks[i] = Task.Run(async () =>
        {
            using var conn = new MySqlConnection(connectionString);
            await conn.OpenAsync();
        });
    }
    await Task.WhenAll(tasks);
}

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}