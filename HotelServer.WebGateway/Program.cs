using Serilog;
using OpenTelemetry.Logs;
using OpenTelemetry.Resources;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;
using HotelServer.WebGateway.Services;
using HotelServer.Accommodation;

var builder = WebApplication.CreateBuilder(args);

// Настройка централизованного логирования
builder.Host.UseSerilog((context, config) => config
    .Enrich.WithProperty("Service", "WebGateway")
    .WriteTo.Seq(context.Configuration["Logging:SeqUrl"])
    .WriteTo.Console());

// Настройка CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Настройка OpenTelemetry (полная конфигурация как в RoomControl)
builder.Services.AddOpenTelemetry()
    .WithTracing(tracerProviderBuilder =>
    {
        tracerProviderBuilder
            .SetResourceBuilder(ResourceBuilder.CreateDefault().AddService("WebGateway"))
            .AddAspNetCoreInstrumentation()
            .AddGrpcClientInstrumentation()
            .AddOtlpExporter(opt =>
                opt.Endpoint = new Uri(builder.Configuration["Logging:OtlpEndpoint"]));
    })
    .WithMetrics(metrics => metrics
        .AddAspNetCoreInstrumentation()
        .AddPrometheusExporter());

builder.Logging.AddOpenTelemetry(options =>
{
    options.SetResourceBuilder(ResourceBuilder.CreateDefault().AddService("WebGateway"));
    options.AddOtlpExporter(opt =>
        opt.Endpoint = new Uri(builder.Configuration["Logging:OtlpEndpoint"]));
});

// Добавление сервисов
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<IKafkaProducerService, KafkaProducerService>();

// Настройка gRPC клиента
builder.Services.AddGrpcClient<AccommodationService.AccommodationServiceClient>(options =>
{
    options.Address = new Uri(builder.Configuration["AccommodationService:Url"] ?? "http://localhost:5010");
})
.ConfigurePrimaryHttpMessageHandler(() =>
{
    var handler = new HttpClientHandler();
    handler.ServerCertificateCustomValidationCallback =
        HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
    return handler;
});

var app = builder.Build();
app.UseOpenTelemetryPrometheusScrapingEndpoint();

// Конфигурация middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();

// Явное отключение эндпоинта /metrics, если не используется Prometheus
app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/metrics"))
    {
        context.Response.StatusCode = StatusCodes.Status200OK;
        return;
    }
    await next();
});

app.MapControllers();
app.Run();