using HotelServer.WebGateway.Models;
using HotelServer.WebGateway.Services;
using Microsoft.AspNetCore.Mvc;

namespace HotelServer.WebGateway.Controllers
{
    [ApiController]
    [Route("api/request")]
    public class ServiceRequestController : ControllerBase
    {
        private readonly IKafkaProducerService _producer;

        public ServiceRequestController(IKafkaProducerService producer)
        {
            _producer = producer;
        }

        [HttpPost("cleaning")]
        public async Task<IActionResult> SendCleaningRequest([FromBody] CleaningRequestDto request)
        {
            var message = new CleanRequestMessage
            {
                Id = Random.Shared.Next(1, int.MaxValue),
                RoomNumber = request.RoomNumber,
                Description = request.Description,
                Status = "Ожидает",
                CreatedAt = DateTime.UtcNow
            };

            await _producer.SendCleaningMessageAsync(message);
            return Ok(new { message = "Заявка на уборку отправлена" });
        }

        [HttpPost("repair")]
        public async Task<IActionResult> SendRepairRequest([FromBody] RepairRequestDto request)
        {
            var message = new RepairRequestMessage
            {
                Id = Random.Shared.Next(1, int.MaxValue),
                RoomNumber = request.RoomNumber,
                Description = request.Description,
                Status = "Ожидает",
                CreatedAt = DateTime.UtcNow
            };

            await _producer.SendRepairMessageAsync(message);
            return Ok(new { message = "Заявка на ремонт отправлена" });
        }
    }

    public class CleaningRequestDto
    {
        public string RoomNumber { get; set; } = null!;
        public string Description { get; set; } = null!;
    }

    public class RepairRequestDto
    {
        public string RoomNumber { get; set; } = null!;
        public string Description { get; set; } = null!;
    }
}