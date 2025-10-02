using Grpc.Net.Client;
using HotelServer.Client;
using Microsoft.AspNetCore.Mvc;

namespace HotelServer.WebGateway.Controllers
{
    [ApiController]
    [Route("api/client")]
    public class ClientController : ControllerBase
    {
        private readonly ClientService.ClientServiceClient _clientService;

        public ClientController()
        {
            // Адрес gRPC-сервиса клиентов
            var channel = GrpcChannel.ForAddress("http://localhost:5006");
            _clientService = new ClientService.ClientServiceClient(channel);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] ClientRequest request)
        {
            var response = await _clientService.AddClientAsync(request);
            return Ok(response);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginClientRequest request)
        {
            var response = await _clientService.LoginClientAsync(request);
            return Ok(response);
        }
    }
}
