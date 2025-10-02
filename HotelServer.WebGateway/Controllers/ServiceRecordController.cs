using Microsoft.AspNetCore.Mvc;
using HotelServer.Accommodation;
using HotelServer.WebGateway.Models;
using Grpc.Core;
using HotelServer.Cmn;
using Microsoft.AspNetCore.Cors;

namespace HotelServer.WebGateway.Controllers
{
    [ApiController]
    [Route("api/services")]
    public class ServiceRecordController : ControllerBase
    {
        private readonly AccommodationService.AccommodationServiceClient _accommodationClient;

        public ServiceRecordController(
            AccommodationService.AccommodationServiceClient accommodationClient)
        {
            _accommodationClient = accommodationClient;
        }

        [HttpPost("add-with-payment")]
        [EnableCors("AllowAll")]
        public async Task<IActionResult> AddServiceWithPayment([FromBody] ServiceRecordRequest request)
        {
            try
            {
                var grpcRequest = new AddServiceWithPaymentRequest
                {
                    AccommodationId = request.AccommodationId,
                    ServiceId = request.ServiceId,
                    Quantity = request.Quantity,
                    PayNow = request.PayNow,
                    PaymentMethod = request.PaymentMethod
                };

                var response = await _accommodationClient.AddServiceWithPaymentAsync(grpcRequest);
                return Ok(new { success = true, service = response.Service });
            }
            catch (RpcException ex)
            {
                return StatusCode(500, new { success = false, message = ex.Status.Detail });
            }
        }

        [HttpGet("available")]
        public async Task<IActionResult> GetAvailableServices()
        {
            try
            {
                // Используем AccommodationService вместо ServiceCatalogService
                var response = await _accommodationClient.GetAllServicesAsync(new Empty());
                return Ok(response.Services);
            }
            catch (RpcException ex)
            {
                return StatusCode(500, new { success = false, message = ex.Status.Detail });
            }
        }


        [HttpPost("add")]
        [EnableCors("AllowAll")]
        public async Task<IActionResult> AddService([FromBody] ServiceRecordRequest request)
        {
            try
            {
                var grpcRequest = new AddServiceRequest
                {
                    AccommodationId = request.AccommodationId,
                    ServiceId = request.ServiceId,
                    Quantity = request.Quantity
                };

                var response = await _accommodationClient.AddServiceAsync(grpcRequest);
                return Ok(new { success = true, service = response.Service });
            }
            catch (RpcException ex)
            {
                return StatusCode(500, new { success = false, message = ex.Status.Detail });
            }
        }
    }
}