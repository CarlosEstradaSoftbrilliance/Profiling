using Microsoft.EntityFrameworkCore;
using Profiling.Context;
using Profiling.Infraestructura;
using Profiling.Metricas;
using Profiling.Services;
using Serilog;
using Serilog.Formatting.Json;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

//var connectionString =
//    builder.Configuration.GetConnectionString("AdventureWorks")
//    ?? Environment.GetEnvironmentVariable("ConnectionStrings__AdventureWorks")
//    ?? throw new InvalidOperationException("Falta la cadena de conexión 'AdventureWorks'.");

builder.Services.AddDbContext<AdventureWorksContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("AdventureWorks")));

builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IHighLoadService, HighLoadService>();
builder.Services.AddSingleton<ProfilingMetrics>();
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console(new JsonFormatter()) // Fuerza a la consola a escupir JSON puro
    .Enrich.FromLogContext() // Captura automáticamente datos del contexto HTTP (TraceId)
    .CreateLogger();
builder.Logging.ClearProviders(); // ◄— Esto borra la consola de texto plano por defecto
builder.Host.UseSerilog();


// Registramos nuestra clase como Singleton para que toda la app use los mismos contadores


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
