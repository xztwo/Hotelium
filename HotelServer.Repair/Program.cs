using HotelServer.Repair.Data;
using HotelServer.Repair.Services;
using Microsoft.EntityFrameworkCore;
using Serilog;
using OpenTelemetry.Logs;
using OpenTelemetry.Resources;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;
using Microsoft.AspNetCore.Server.Kestrel.Core;

var builder = WebApplication.CreateBuilder(args);

// ==== Serilog ====
builder.Host.UseSerilog((ctx, config) =>
    config.Enrich.WithProperty("Service", "Repair")
          .WriteTo.Console()
          .WriteTo.Seq(ctx.Configuration["Logging:SeqUrl"] ?? "http://localhost:8081"));

// ==== Kestrel: HTTP/1.1 � HTTP/2 ====
builder.WebHost.ConfigureKestrel(options =>
{
    options.ConfigureEndpointDefaults(lo =>
    {
        lo.Protocols = HttpProtocols.Http1AndHttp2;
    });
});

// ==== OpenTelemetry ====
builder.Services.AddOpenTelemetry()
    .ConfigureResource(res => res.AddService("Repair"))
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
    logging.SetResourceBuilder(ResourceBuilder.CreateDefault().AddService("Repair"));
    logging.AddOtlpExporter(opt =>
        opt.Endpoint = new Uri(builder.Configuration["Logging:OtlpEndpoint"] ?? "http://localhost:4317"));
});

// ==== DbContext ====
builder.Services.AddDbContext<RepairDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("RepairConnection")));

// ==== gRPC ====
builder.Services.AddGrpc();

// ==== Kafka Consumer ====
builder.Services.AddHostedService<KafkaConsumerService>();

var app = builder.Build();

// Инициализация БД и сидирование тестовых данных
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<RepairDbContext>();
    await db.Database.EnsureCreatedAsync();
    if (!db.RepairRequests.Any())
    {
        db.RepairRequests.AddRange(
            new HotelServer.Repair.Models.RepairRequestModel
            {
                RoomNumber = "104",
                Description = "Не работает кондиционер",
                Completed = false,
                Status = "Ожидает"
            },
            new HotelServer.Repair.Models.RepairRequestModel
            {
                RoomNumber = "207",
                Description = "Протечка в ванной",
                Completed = false,
                Status = "В работе"
            },
            new HotelServer.Repair.Models.RepairRequestModel
            {
                RoomNumber = "312",
                Description = "Замена лампочки",
                Completed = true,
                Status = "Завершено"
            }
        );
        await db.SaveChangesAsync();
    }
}

app.UseRouting();

app.UseEndpoints(endpoints =>
{
    endpoints.MapGrpcService<RepairServiceImpl>();
    endpoints.MapGet("/", () => "Repair service is running");
    endpoints.MapPrometheusScrapingEndpoint();
});

app.Run();
