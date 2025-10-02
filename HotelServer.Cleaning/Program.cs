using HotelServer.Cleaning.Data;
using HotelServer.Cleaning.Services;
using Microsoft.EntityFrameworkCore;
using Serilog;
using OpenTelemetry.Logs;
using OpenTelemetry.Resources;
using OpenTelemetry;
using OpenTelemetry.Exporter;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;
using Microsoft.AspNetCore.Server.Kestrel.Core;

var builder = WebApplication.CreateBuilder(args);

// ==== Serilog ====
builder.Host.UseSerilog((ctx, config) =>
    config.Enrich.WithProperty("Service", "Cleaning")
          .WriteTo.Console()
          .WriteTo.Seq(ctx.Configuration["Logging:SeqUrl"] ?? "http://localhost:8081"));

// ==== ��������� HTTP/1.1 � HTTP/2 � Kestrel ====
builder.WebHost.ConfigureKestrel(options =>
{
    options.ConfigureEndpointDefaults(lo =>
    {
        lo.Protocols = HttpProtocols.Http1AndHttp2;
    });
});

// ==== OpenTelemetry ====
builder.Services.AddOpenTelemetry()
    .ConfigureResource(res => res.AddService("Cleaning"))
    .WithTracing(tracer => tracer
        .AddAspNetCoreInstrumentation()
        .AddGrpcClientInstrumentation()
        .AddHttpClientInstrumentation()
        .AddOtlpExporter(opt =>
        {
            opt.Endpoint = new Uri(builder.Configuration["Logging:OtlpEndpoint"] ?? "http://localhost:4317");
        }))
    .WithMetrics(metrics =>
        metrics
            .AddAspNetCoreInstrumentation()
            .AddRuntimeInstrumentation()
            .AddProcessInstrumentation()
            .AddPrometheusExporter());

builder.Logging.AddOpenTelemetry(logging =>
{
    logging.SetResourceBuilder(ResourceBuilder.CreateDefault().AddService("Cleaning"));
    logging.AddOtlpExporter(opt =>
        opt.Endpoint = new Uri(builder.Configuration["Logging:OtlpEndpoint"] ?? "http://localhost:4317"));
});

// ==== DbContext ====
builder.Services.AddDbContext<CleaningDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("CleaningConnection")));

// ==== gRPC ====
builder.Services.AddGrpc();

// ==== Kafka Consumer ====
builder.Services.AddHostedService<KafkaConsumerService>();

var app = builder.Build();

// Инициализация базы данных и сидирование тестовых данных
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CleaningDbContext>();
    await db.Database.EnsureCreatedAsync();
    if (!db.CleanRequests.Any())
    {
        db.CleanRequests.AddRange(
            new HotelServer.Cleaning.Models.CleanRequest
            {
                RoomNumber = "101",
                Description = "Уборка после выезда",
                Completed = false,
                Status = "Ожидает"
            },
            new HotelServer.Cleaning.Models.CleanRequest
            {
                RoomNumber = "202",
                Description = "Смена постельного белья",
                Completed = false,
                Status = "Запланирована"
            },
            new HotelServer.Cleaning.Models.CleanRequest
            {
                RoomNumber = "305",
                Description = "Генеральная уборка",
                Completed = false,
                Status = "В работе"
            }
        );
        await db.SaveChangesAsync();
    }
}

app.UseRouting();

app.UseEndpoints(endpoints =>
{
    endpoints.MapGrpcService<CleaningServiceImpl>();
    endpoints.MapGet("/", () => "Cleaning service is running");
    endpoints.MapPrometheusScrapingEndpoint();
});

app.Run();
