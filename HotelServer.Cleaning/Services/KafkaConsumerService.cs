using Confluent.Kafka;
using HotelServer.Cleaning.Data;
using HotelServer.Cleaning.Models;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace HotelServer.Cleaning.Services
{
    public class KafkaConsumerService : BackgroundService
    {
        private readonly ILogger<KafkaConsumerService> _logger;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly string _topic;
        private readonly ConsumerConfig _consumerConfig;

        public KafkaConsumerService(ILogger<KafkaConsumerService> logger, IConfiguration config, IServiceScopeFactory scopeFactory)
        {
            _logger = logger;
            _scopeFactory = scopeFactory;

            _topic = config["Kafka:Topic"];

            _consumerConfig = new ConsumerConfig
            {
                BootstrapServers = config["Kafka:BootstrapServers"],
                GroupId = config["Kafka:GroupId"],
                AutoOffsetReset = AutoOffsetReset.Earliest,
                EnableAutoCommit = true
            };
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var consumer = new ConsumerBuilder<Ignore, string>(_consumerConfig).Build();
            consumer.Subscribe(_topic);

            _logger.LogInformation("Kafka consumer started, listening topic {Topic}", _topic);

            try
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    try
                    {
                        var cr = consumer.Consume(stoppingToken);
                        if (cr?.Message?.Value != null)
                        {
                            _logger.LogInformation("Received message from Kafka: {Value}", cr.Message.Value);

                            // Парсим JSON в CleanRequest (если нужно, можно настроить DTO)
                            var cleanRequest = JsonSerializer.Deserialize<CleanRequest>(cr.Message.Value);

                            if (cleanRequest != null)
                            {
                                // Записываем в базу
                                using var scope = _scopeFactory.CreateScope();
                                var db = scope.ServiceProvider.GetRequiredService<CleaningDbContext>();

                                // Очистим Id, чтобы не было конфликтов, пусть EF создаст
                                cleanRequest.Id = 0;
                                cleanRequest.Completed = false;
                                cleanRequest.Status = "Ожидает";
                                cleanRequest.CreatedAt = DateTime.UtcNow;

                                db.CleanRequests.Add(cleanRequest);
                                await db.SaveChangesAsync(stoppingToken);

                                _logger.LogInformation("Added cleaning request to DB, Room: {RoomNumber}", cleanRequest.RoomNumber);
                            }
                        }
                    }
                    catch (ConsumeException ex)
                    {
                        _logger.LogError(ex, "Kafka consume error");
                    }
                    catch (JsonException ex)
                    {
                        _logger.LogError(ex, "JSON deserialization error");
                    }
                }
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Kafka consumer stopped");
            }
            finally
            {
                consumer.Close();
            }
        }
    }
}
