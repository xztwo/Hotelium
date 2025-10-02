using Confluent.Kafka;
using HotelServer.WebGateway.Models;
using System.Text.Json;

namespace HotelServer.WebGateway.Services
{
    public interface IKafkaProducerService
    {
        Task SendCleaningMessageAsync(CleanRequestMessage message);
        Task SendRepairMessageAsync(RepairRequestMessage message);
    }

    public class KafkaProducerService : IKafkaProducerService
    {
        private readonly IProducer<Null, string> _producer;
        private readonly string _cleaningTopic;
        private readonly string _repairTopic;

        public KafkaProducerService(IConfiguration configuration)
        {
            var config = new ProducerConfig
            {
                BootstrapServers = configuration["Kafka:BootstrapServers"]
            };
            _producer = new ProducerBuilder<Null, string>(config).Build();
            _cleaningTopic = configuration["Kafka:CleaningTopic"] ?? "cleaning-requests";
            _repairTopic = configuration["Kafka:RepairTopic"] ?? "repair-requests";
        }

        public async Task SendCleaningMessageAsync(CleanRequestMessage message)
        {
            await SendMessageAsync(_cleaningTopic, message);
        }

        public async Task SendRepairMessageAsync(RepairRequestMessage message)
        {
            await SendMessageAsync(_repairTopic, message);
        }

        private async Task SendMessageAsync<T>(string topic, T message)
        {
            string jsonMessage = JsonSerializer.Serialize(message);
            await _producer.ProduceAsync(topic, new Message<Null, string> { Value = jsonMessage });
        }
    }
}