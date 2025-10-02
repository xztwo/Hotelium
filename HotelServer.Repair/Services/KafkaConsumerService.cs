using Confluent.Kafka;
using HotelServer.Repair.Data;
using HotelServer.Repair.Models;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;

namespace HotelServer.Repair.Services
{
    public class KafkaConsumerService : BackgroundService
    {
        private readonly ILogger<KafkaConsumerService> _logger;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly string _topic;
        private readonly ConsumerConfig _consumerConfig;

        public KafkaConsumerService(
            ILogger<KafkaConsumerService> logger,
            IConfiguration config,
            IServiceScopeFactory scopeFactory)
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
                            _logger.LogInformation("Received repair request: {Value}", cr.Message.Value);

                            // Десериализация JSON в объект RepairRequest
                            var repairRequest = JsonSerializer.Deserialize<RepairRequestModel>(cr.Message.Value);

                            if (repairRequest != null)
                            {
                                using var scope = _scopeFactory.CreateScope();
                                var db = scope.ServiceProvider.GetRequiredService<RepairDbContext>();

                                // Сброс ID для автоинкремента в БД
                                repairRequest.Id = 0;

                                // Установка статусов по умолчанию
                                repairRequest.Completed = false;
                                repairRequest.Status = "Ожидает";
                                repairRequest.CreatedAt = DateTime.UtcNow;

                                // Добавление в БД
                                db.RepairRequests.Add(repairRequest);
                                await db.SaveChangesAsync(stoppingToken);

                                _logger.LogInformation("Repair request added, Room: {RoomNumber}, Description: {Description}",
                                    repairRequest.RoomNumber, repairRequest.Description);
                            }
                            else
                            {
                                _logger.LogWarning("Deserialized repair request is null");
                            }
                        }
                    }
                    catch (ConsumeException ex)
                    {
                        _logger.LogError(ex, "Kafka consume error: {Reason}", ex.Error.Reason);
                    }
                    catch (JsonException ex)
                    {
                        _logger.LogError(ex, "JSON deserialization error: {Message}", ex.Message);
                    }
                    catch (DbUpdateException ex)
                    {
                        _logger.LogError(ex, "Database update error: {Message}", ex.Message);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Unexpected error: {Message}", ex.Message);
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
                _logger.LogInformation("Kafka consumer closed");
            }
        }
    }
}