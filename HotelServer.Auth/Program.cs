using HotelServer.Auth.Services;
using HotelServer.Auth.Data;
using Microsoft.EntityFrameworkCore;
using HotelServer.Auth.Models;
using Serilog;
using OpenTelemetry.Logs;
using OpenTelemetry.Resources;
using OpenTelemetry;
using OpenTelemetry.Exporter;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;
using Microsoft.AspNetCore.Server.Kestrel.Core;

var builder = WebApplication.CreateBuilder(args);

// Настройка Serilog
builder.Host.UseSerilog((context, config) =>
{
    config
        .Enrich.WithProperty("Service", "Auth") // замените на Accom, Auth и т.д.
        .WriteTo.Seq("http://localhost:8081")
        .WriteTo.Console();
});

// Обязательно: разрешить HTTP/1.1
builder.WebHost.ConfigureKestrel(options =>
{
    options.ConfigureEndpointDefaults(lo =>
    {
        lo.Protocols = HttpProtocols.Http1AndHttp2;
    });
});

// Настройка OpenTelemetry
builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource.AddService("Auth"))
    .WithMetrics(metrics =>
    {
        metrics
            .AddAspNetCoreInstrumentation()
            .AddRuntimeInstrumentation()
            .AddProcessInstrumentation()
            .AddPrometheusExporter();
    })
    .WithTracing(tracing =>
    {
        tracing
            .AddAspNetCoreInstrumentation()
            .AddGrpcClientInstrumentation()
            .AddOtlpExporter(opt =>
            {
                opt.Endpoint = new Uri("http://localhost:4317");
            });
    });

// Конфигурация БД
builder.Services.AddDbContext<AuthDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PostgresConnection")));

// gRPC
builder.Services.AddGrpc();

var app = builder.Build();
// Применение миграций и инициализация БД
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AuthDbContext>();

    // Создаем БД, если не существует
    await db.Database.EnsureCreatedAsync();

    // Добавляем тестовые данные, если таблица пуста
    if (!db.Users.Any())
    {
        db.Users.AddRange(
            new Users
            {
                Username = "Admin",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123"),
                Role = "admin"
            },
            new Users
            {
                Username = "Repairman",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Repairman123"),
                Role = "repairman"
            },
            new Users
            {
                Username = "Cleaner",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Cleaner123"),
                Role = "cleaner"
            },
            new Users
            {
                Username = "Sysadmin",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Sysadmin123"),
                Role = "sysadmin"
            }
        );
        await db.SaveChangesAsync();
    }
}

// Важно: включаем /metrics endpoint для Prometheus
app.UseRouting();
app.UseEndpoints(endpoints =>
{
    endpoints.MapGrpcService<AuthServiceImpl>();
    endpoints.MapGet("/", () => "Service is running");
    endpoints.MapPrometheusScrapingEndpoint();
});

app.Run();