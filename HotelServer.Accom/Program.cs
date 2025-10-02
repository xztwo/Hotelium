using Grpc.Net.Client;
using HotelServer.Accom.Data;
using HotelServer.Accom.Services;
using HotelServer.Booking; // Для gRPC клиентов
using HotelServer.RoomControl;
using HotelServer.Client;
using Microsoft.EntityFrameworkCore;
using Serilog;
using OpenTelemetry.Logs;
using OpenTelemetry.Resources;
using OpenTelemetry;
using OpenTelemetry.Exporter;
using OpenTelemetry.Trace;
using OpenTelemetry.Metrics;
using Microsoft.AspNetCore.Server.Kestrel.Core;

var builder = WebApplication.CreateBuilder(args);

// ==== Serilog ====
builder.Host.UseSerilog((ctx, config) =>
    config.Enrich.WithProperty("Service", "Accom")
          .WriteTo.Console()
          .WriteTo.Seq(ctx.Configuration["Logging:SeqUrl"] ?? "http://localhost:8081"));

// ==== Kestrel (HTTP/1.1 + HTTP/2) ====
builder.WebHost.ConfigureKestrel(options =>
{
    options.ConfigureEndpointDefaults(lo =>
    {
        lo.Protocols = HttpProtocols.Http1AndHttp2;
    });
});

// ==== OpenTelemetry ====
builder.Services.AddOpenTelemetry()
    .ConfigureResource(res => res.AddService("Accom"))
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
    logging.SetResourceBuilder(ResourceBuilder.CreateDefault().AddService("Accom"));
    logging.AddOtlpExporter(opt =>
        opt.Endpoint = new Uri(builder.Configuration["Logging:OtlpEndpoint"] ?? "http://localhost:4317"));
});

// ==== DbContext ====
builder.Services.AddDbContext<AccommodationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("BookingConnection")));

// ==== gRPC Clients ====
builder.Services.AddSingleton<ClientService.ClientServiceClient>(services =>
{
    var config = services.GetRequiredService<IConfiguration>();
    var url = config["ClientService:Url"] ?? "http://localhost:5006";
    var channel = GrpcChannel.ForAddress(url);
    return new ClientService.ClientServiceClient(channel);
});

builder.Services.AddSingleton<RoomService.RoomServiceClient>(services =>
{
    var config = services.GetRequiredService<IConfiguration>();
    var url = config["RoomService:Url"] ?? "http://localhost:5008";
    var channel = GrpcChannel.ForAddress(url);
    return new RoomService.RoomServiceClient(channel);
});

builder.Services.AddSingleton<BookingService.BookingServiceClient>(services =>
{
    var config = services.GetRequiredService<IConfiguration>();
    var url = config["BookingService:Url"] ?? "http://localhost:5002";
    var channel = GrpcChannel.ForAddress(url);
    return new BookingService.BookingServiceClient(channel);
});

// ==== gRPC сервер ====
builder.Services.AddGrpc();

var app = builder.Build();

app.UseRouting();

app.UseEndpoints(endpoints =>
{
    endpoints.MapGrpcService<AccommodationServiceImpl>();
    endpoints.MapGet("/", () => "Accommodation Service is running");
    endpoints.MapPrometheusScrapingEndpoint(); // Для Prometheus
});

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AccommodationDbContext>();
    await db.Database.EnsureCreatedAsync();
    if (!db.ServiceCatalogs.Any())
    {
        db.ServiceCatalogs.AddRange(
            new HotelServer.Accom.Models.ServiceCatalog { Name = "Завтрак", Description = "Континентальный завтрак", Price = 500 },
            new HotelServer.Accom.Models.ServiceCatalog { Name = "SPA", Description = "Посещение SPA-зоны", Price = 2000 },
            new HotelServer.Accom.Models.ServiceCatalog { Name = "Трансфер", Description = "Трансфер до аэропорта", Price = 1500 },
            new HotelServer.Accom.Models.ServiceCatalog { Name = "Поздний выезд", Description = "Поздний выезд до 18:00", Price = 1000 },
            new HotelServer.Accom.Models.ServiceCatalog { Name = "Уборка номера", Description = "Ежедневная уборка номера", Price = 300 }
        );
        await db.SaveChangesAsync();
    }
    if (!db.Accommodations.Any())
    {
        db.Accommodations.AddRange(
            new HotelServer.Accom.Models.Accommodations { RoomId = 1, CheckInDate = DateTime.UtcNow.AddDays(-5), PlannedCheckOutDate = DateTime.UtcNow.AddDays(2), Status = "Active", BasePrice = 3500, TotalCost = 24500, PaidAmount = 24500 },
            new HotelServer.Accom.Models.Accommodations { RoomId = 2, CheckInDate = DateTime.UtcNow.AddDays(-2), PlannedCheckOutDate = DateTime.UtcNow.AddDays(3), Status = "Active", BasePrice = 7000, TotalCost = 35000, PaidAmount = 20000 },
            new HotelServer.Accom.Models.Accommodations { RoomId = 3, CheckInDate = DateTime.UtcNow.AddDays(-1), PlannedCheckOutDate = DateTime.UtcNow.AddDays(1), Status = "Active", BasePrice = 5000, TotalCost = 10000, PaidAmount = 10000 },
            new HotelServer.Accom.Models.Accommodations { RoomId = 4, CheckInDate = DateTime.UtcNow.AddDays(-3), PlannedCheckOutDate = DateTime.UtcNow.AddDays(2), Status = "Active", BasePrice = 4000, TotalCost = 20000, PaidAmount = 15000 },
            new HotelServer.Accom.Models.Accommodations { RoomId = 5, CheckInDate = DateTime.UtcNow.AddDays(-4), PlannedCheckOutDate = DateTime.UtcNow.AddDays(1), Status = "Active", BasePrice = 2500, TotalCost = 7500, PaidAmount = 7500 }
        );
        await db.SaveChangesAsync();
    }
}

app.Run();
