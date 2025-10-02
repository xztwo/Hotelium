using HotelServer.Booking;
using HotelServer.RoomControl.Data;
using HotelServer.RoomControl.Services;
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
    config.Enrich.WithProperty("Service", "RoomControl")
          .WriteTo.Console()
          .WriteTo.Seq(ctx.Configuration["Logging:SeqUrl"] ?? "http://localhost:8081"));

// ==== Kestrel: ��������� HTTP/1.1 � HTTP/2 ====
builder.WebHost.ConfigureKestrel(options =>
{
    options.ConfigureEndpointDefaults(lo =>
    {
        lo.Protocols = HttpProtocols.Http1AndHttp2;
    });
});

// ==== OpenTelemetry ====
builder.Services.AddOpenTelemetry()
    .ConfigureResource(res => res.AddService("RoomControl"))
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
    logging.SetResourceBuilder(ResourceBuilder.CreateDefault().AddService("RoomControl"));
    logging.AddOtlpExporter(opt =>
        opt.Endpoint = new Uri(builder.Configuration["Logging:OtlpEndpoint"] ?? "http://localhost:4317"));
});

// ==== DbContext ====
builder.Services.AddDbContext<RoomDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("RoomConnection")));

// ==== gRPC ������� ====
builder.Services.AddGrpcClient<BookingService.BookingServiceClient>(options =>
{
    options.Address = new Uri(builder.Configuration["BookingService:Url"] ?? "https://localhost:5003");
})
.ConfigurePrimaryHttpMessageHandler(() =>
{
    return new HttpClientHandler
    {
        // ��������� �������� TLS-����������� (������ ��� ����������!)
        ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
    };
});


// ==== gRPC ������ ====
builder.Services.AddGrpc();

var app = builder.Build();

// ������������� ���� ������
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<RoomDbContext>();
    await db.Database.EnsureCreatedAsync();
    if (!db.Rooms.Any())
    {
        db.Rooms.AddRange(
            new HotelServer.RoomControl.Models.RoomEntity { RoomNumber = "101", Type = "Стандарт", Capacity = 2, PricePerNight = 3500 },
            new HotelServer.RoomControl.Models.RoomEntity { RoomNumber = "102", Type = "Люкс", Capacity = 3, PricePerNight = 7000 },
            new HotelServer.RoomControl.Models.RoomEntity { RoomNumber = "103", Type = "Семейный", Capacity = 4, PricePerNight = 5000 },
            new HotelServer.RoomControl.Models.RoomEntity { RoomNumber = "104", Type = "Студия", Capacity = 2, PricePerNight = 4000 },
            new HotelServer.RoomControl.Models.RoomEntity { RoomNumber = "105", Type = "Эконом", Capacity = 1, PricePerNight = 2500 }
        );
        await db.SaveChangesAsync();
    }
}

app.UseRouting();

app.UseEndpoints(endpoints =>
{
    endpoints.MapGrpcService<RoomServiceImpl>();
    endpoints.MapGet("/", () => "RoomControl service is running");
    endpoints.MapPrometheusScrapingEndpoint();
});

app.Run();
