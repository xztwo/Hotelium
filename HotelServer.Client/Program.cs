using HotelServer.Client.Data;
using HotelServer.Client.Services;
using Microsoft.EntityFrameworkCore;
using Serilog;
using OpenTelemetry.Logs;
using OpenTelemetry.Resources;
using OpenTelemetry;
using OpenTelemetry.Exporter;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using BCrypt.Net;

var builder = WebApplication.CreateBuilder(args);

// ==== Serilog ====
builder.Host.UseSerilog((ctx, config) =>
    config.Enrich.WithProperty("Service", "Client")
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
    .ConfigureResource(res => res.AddService("Client"))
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
    logging.SetResourceBuilder(ResourceBuilder.CreateDefault().AddService("Client"));
    logging.AddOtlpExporter(opt =>
        opt.Endpoint = new Uri(builder.Configuration["Logging:OtlpEndpoint"] ?? "http://localhost:4317"));
});

// ==== DbContext ====
builder.Services.AddDbContext<ClientDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("ClientConnection")));

// ==== gRPC ====
builder.Services.AddGrpc();

var app = builder.Build();

// ������������� ���� ������
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ClientDbContext>();
    await db.Database.EnsureCreatedAsync();
    if (!db.Clients.Any())
    {
        db.Clients.AddRange(
            new HotelServer.Client.Models.Clients { LastName = "Иванов", FirstName = "Иван", MiddleName = "Иванович", Phone = "+79990001111", PassportSeries = "1234", PassportNumber = "567890", Email = "ivanov@example.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("test123") },
            new HotelServer.Client.Models.Clients { LastName = "Петров", FirstName = "Петр", MiddleName = "Петрович", Phone = "+79990002222", PassportSeries = "2345", PassportNumber = "678901", Email = "petrov@example.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("test123") },
            new HotelServer.Client.Models.Clients { LastName = "Сидорова", FirstName = "Мария", MiddleName = "Алексеевна", Phone = "+79990003333", PassportSeries = "3456", PassportNumber = "789012", Email = "sidorova@example.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("test123") },
            new HotelServer.Client.Models.Clients { LastName = "Кузнецов", FirstName = "Алексей", MiddleName = "Владимирович", Phone = "+79990004444", PassportSeries = "4567", PassportNumber = "890123", Email = "kuznetsov@example.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("test123") },
            new HotelServer.Client.Models.Clients { LastName = "Смирнова", FirstName = "Екатерина", MiddleName = "Игоревна", Phone = "+79990005555", PassportSeries = "5678", PassportNumber = "901234", Email = "smirnova@example.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("test123") }
        );
        await db.SaveChangesAsync();
    }
}

app.UseRouting();

app.UseEndpoints(endpoints =>
{
    endpoints.MapGrpcService<ClientServiceImpl>();
    endpoints.MapGet("/", () => "Client service is running");
    endpoints.MapPrometheusScrapingEndpoint();
});

app.Run();
