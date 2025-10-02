using Grpc.Net.Client;
using HotelServer.Booking.Data;
using HotelServer.Booking.Services;
using HotelServer.RoomControl;
using HotelServer.Client;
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
    config.Enrich.WithProperty("Service", "Booking")
          .WriteTo.Console()
          .WriteTo.Seq(ctx.Configuration["Logging:SeqUrl"] ?? "http://localhost:8081"));

// ==== ��������� HTTP/1.1 � HTTP/2 ��� Kestrel ====
builder.WebHost.ConfigureKestrel(options =>
{
    options.ConfigureEndpointDefaults(lo =>
    {
        lo.Protocols = HttpProtocols.Http1AndHttp2;
    });
});

// ==== OpenTelemetry ====
builder.Services.AddOpenTelemetry()
    .ConfigureResource(res => res.AddService("Booking"))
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
    logging.SetResourceBuilder(ResourceBuilder.CreateDefault().AddService("Booking"));
    logging.AddOtlpExporter(opt =>
        opt.Endpoint = new Uri(builder.Configuration["Logging:OtlpEndpoint"] ?? "http://localhost:4317"));
});

// ==== gRPC Clients ====
builder.Services.AddSingleton<ClientService.ClientServiceClient>(services =>
{
    var config = services.GetRequiredService<IConfiguration>();
    var url = config["ClientService:Url"] ?? "https://localhost:5007";
    var channel = GrpcChannel.ForAddress(url);
    return new ClientService.ClientServiceClient(channel);
});

builder.Services.AddSingleton<RoomService.RoomServiceClient>(services =>
{
    var config = services.GetRequiredService<IConfiguration>();
    var url = config["RoomService:Url"] ?? "https://localhost:5009"; 
    var httpHandler = new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
    };
    var channel = GrpcChannel.ForAddress(url, new GrpcChannelOptions { HttpHandler = httpHandler });
    return new RoomService.RoomServiceClient(channel);
});

// ==== DbContext ====
builder.Services.AddDbContext<BookingDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("BookingConnection")));

// ==== gRPC ====
builder.Services.AddGrpc();

var app = builder.Build();

app.UseRouting();

app.UseEndpoints(endpoints =>
{
    endpoints.MapGrpcService<ConferenceRoomServiceImpl>();
    endpoints.MapGrpcService<BookingServiceImpl>();
    endpoints.MapGet("/", () => "Booking Service is running");
    endpoints.MapPrometheusScrapingEndpoint();
});

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BookingDbContext>();
    // Для локальной разработки: гарантированно пересоздать схему
    await db.Database.EnsureDeletedAsync();
    await db.Database.EnsureCreatedAsync();
    if (!db.BookingRecords.Any())
    {
        db.BookingRecords.AddRange(
            new HotelServer.Booking.Models.BookingRecord { ClientId = 1, CheckInDate = DateTime.UtcNow.AddDays(1), CheckOutDate = DateTime.UtcNow.AddDays(5), Status = "Active", NumOfGuests = 2, RoomId = 1 },
            new HotelServer.Booking.Models.BookingRecord { ClientId = 2, CheckInDate = DateTime.UtcNow.AddDays(2), CheckOutDate = DateTime.UtcNow.AddDays(6), Status = "Active", NumOfGuests = 1, RoomId = 2 },
            new HotelServer.Booking.Models.BookingRecord { ClientId = 3, CheckInDate = DateTime.UtcNow.AddDays(3), CheckOutDate = DateTime.UtcNow.AddDays(7), Status = "Active", NumOfGuests = 3, RoomId = 3 },
            new HotelServer.Booking.Models.BookingRecord { ClientId = 4, CheckInDate = DateTime.UtcNow.AddDays(4), CheckOutDate = DateTime.UtcNow.AddDays(8), Status = "Active", NumOfGuests = 2, RoomId = 4 },
            new HotelServer.Booking.Models.BookingRecord { ClientId = 5, CheckInDate = DateTime.UtcNow.AddDays(5), CheckOutDate = DateTime.UtcNow.AddDays(9), Status = "Active", NumOfGuests = 1, RoomId = 5 }
        );
        await db.SaveChangesAsync();
    }
}

app.Run();
