using Grpc.Core;
using HotelServer.Booking.Data;
using HotelServer.Booking.Models;
using HotelServer.Client;
using HotelServer.Cmn;
using Microsoft.EntityFrameworkCore;

namespace HotelServer.Booking.Services
{
    public class ConferenceRoomServiceImpl : ConferenceRoomService.ConferenceRoomServiceBase
    {
        private readonly BookingDbContext _db;
        private readonly ClientService.ClientServiceClient _clientService;
        private readonly ILogger<ConferenceRoomServiceImpl> _logger;

        public ConferenceRoomServiceImpl(
            BookingDbContext db,
            ClientService.ClientServiceClient clientService,
            ILogger<ConferenceRoomServiceImpl> logger)
        {
            _db = db;
            _clientService = clientService;
            _logger = logger;
        }

        public override async Task<ConferenceBookingResponse> CreateConferenceBooking(
            CreateConferenceBookingRequest request, ServerCallContext context)
        {
            try
            {
                var clientResponse = await _clientService.GetClientAsync(new GetClientRequest { Id = request.ClientId });
                if (!clientResponse.Success)
                    return new ConferenceBookingResponse { Success = false, Message = "Клиент не найден" };

                var startTime = DateTime.Parse(request.StartTime, null, System.Globalization.DateTimeStyles.RoundtripKind).ToUniversalTime();
                var endTime = DateTime.Parse(request.EndTime, null, System.Globalization.DateTimeStyles.RoundtripKind).ToUniversalTime();

                var isAvailable = await IsTimeSlotAvailable(startTime, endTime);
                if (!isAvailable)
                    return new ConferenceBookingResponse { Success = false, Message = "Зал занят в выбранное время" };

                var booking = new ConferenceRoomBooking
                {
                    ClientId = request.ClientId,
                    StartTime = startTime,
                    EndTime = endTime,
                    GuestsCount = request.GuestsCount,
                    Notes = request.Notes,
                    Status = "Active"
                };

                await _db.ConferenceRoomBookings.AddAsync(booking);
                await _db.SaveChangesAsync();

                return new ConferenceBookingResponse
                {
                    Success = true,
                    Message = "Конференц-зал успешно забронирован",
                    Booking = MapToProtoBooking(booking, clientResponse.FullName)
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating conference room booking");
                return new ConferenceBookingResponse { Success = false, Message = ex.Message };
            }
        }

        public override async Task<ConferenceBookingsResponse> GetConferenceBookings(
            GetConferenceBookingsRequest request, ServerCallContext context)
        {
            try
            {
                var statusFilter = request.StatusFilter;
                var query = _db.ConferenceRoomBookings.AsQueryable();

                if (statusFilter != "All")
                    query = query.Where(b => b.Status == statusFilter);

                var bookings = await query.ToListAsync();
                var response = new ConferenceBookingsResponse();

                foreach (var booking in bookings)
                {
                    var clientResponse = await _clientService.GetClientAsync(
                        new GetClientRequest { Id = booking.ClientId });

                    response.Bookings.Add(new ConferenceBooking
                    {
                        Id = booking.Id,
                        ClientId = booking.ClientId,
                        ClientName = clientResponse.FullName,
                        StartTime = booking.StartTime.ToString("o"),
                        EndTime = booking.EndTime.ToString("o"),
                        GuestsCount = booking.GuestsCount,
                        Notes = booking.Notes ?? string.Empty,
                        Status = booking.Status,
                        CreatedAt = booking.CreatedAt.ToString("o")
                    });
                }

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting conference bookings");
                throw;
            }
        }

        public override async Task<ConferenceBookingResponse> GetConferenceBooking(
            GetConferenceBookingRequest request, ServerCallContext context)
        {
            try
            {
                var booking = await _db.ConferenceRoomBookings.FindAsync(request.Id);
                if (booking == null)
                    return new ConferenceBookingResponse { Success = false, Message = "Бронирование не найдено" };

                var clientResponse = await _clientService.GetClientAsync(
                    new GetClientRequest { Id = booking.ClientId });

                return new ConferenceBookingResponse
                {
                    Success = true,
                    Booking = MapToProtoBooking(booking, clientResponse.FullName)
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting conference booking (ID: {request.Id})");
                return new ConferenceBookingResponse { Success = false, Message = ex.Message };
            }
        }

        public override async Task<ConferenceBookingResponse> UpdateConferenceBooking(
    UpdateConferenceBookingRequest request, ServerCallContext context)
        {
            try
            {
                var booking = await _db.ConferenceRoomBookings.FindAsync(request.Id);
                if (booking == null)
                    return new ConferenceBookingResponse { Success = false, Message = "Бронирование не найдено" };

                if (booking.Status != "Active")
                    return new ConferenceBookingResponse { Success = false, Message = "Только активные бронирования можно редактировать" };

                // Проверяем нового клиента
                var clientResponse = await _clientService.GetClientAsync(
                    new GetClientRequest { Id = request.ClientId });

                if (!clientResponse.Success)
                    return new ConferenceBookingResponse { Success = false, Message = "Клиент не найден" };

                var startTime = DateTime.Parse(request.StartTime, null, System.Globalization.DateTimeStyles.RoundtripKind).ToUniversalTime();
                var endTime = DateTime.Parse(request.EndTime, null, System.Globalization.DateTimeStyles.RoundtripKind).ToUniversalTime();

                // Проверяем доступность зала (исключая текущее бронирование)
                var isAvailable = await IsTimeSlotAvailable(
                    startTime,
                    endTime,
                    request.Id);

                if (!isAvailable)
                    return new ConferenceBookingResponse { Success = false, Message = "Зал занят в выбранное время" };

                // Обновляем данные
                booking.ClientId = request.ClientId; // Обновляем клиента
                booking.StartTime = startTime;
                booking.EndTime = endTime;
                booking.GuestsCount = request.GuestsCount;
                booking.Notes = request.Notes;

                _db.ConferenceRoomBookings.Update(booking);
                await _db.SaveChangesAsync();

                return new ConferenceBookingResponse
                {
                    Success = true,
                    Message = "Бронирование успешно обновлено",
                    Booking = MapToProtoBooking(booking, clientResponse.FullName)
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating conference booking (ID: {request.Id})");
                return new ConferenceBookingResponse { Success = false, Message = ex.Message };
            }
        }

        public override async Task<OperationResponse> CancelConferenceBooking(
            CancelConferenceBookingRequest request, ServerCallContext context)
        {
            try
            {
                var booking = await _db.ConferenceRoomBookings.FindAsync(request.Id);
                if (booking == null)
                    return new OperationResponse { Success = false, Message = "Бронирование не найдено" };

                if (booking.Status == "Cancelled")
                    return new OperationResponse { Success = false, Message = "Бронирование уже отменено" };

                if (booking.Status == "Completed")
                    return new OperationResponse { Success = false, Message = "Завершенное бронирование нельзя отменить" };

                booking.Status = "Cancelled";
                _db.ConferenceRoomBookings.Update(booking);
                await _db.SaveChangesAsync();

                return new OperationResponse { Success = true, Message = "Бронирование успешно отменено" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error cancelling conference booking (ID: {request.Id})");
                return new OperationResponse { Success = false, Message = ex.Message };
            }
        }

        public override async Task<OperationResponse> CompleteConferenceBooking(
            CompleteConferenceBookingRequest request, ServerCallContext context)
        {
            try
            {
                var booking = await _db.ConferenceRoomBookings.FindAsync(request.Id);
                if (booking == null)
                    return new OperationResponse { Success = false, Message = "Бронирование не найдено" };

                if (booking.Status == "Completed")
                    return new OperationResponse { Success = false, Message = "Бронирование уже завершено" };

                if (booking.Status == "Cancelled")
                    return new OperationResponse { Success = false, Message = "Отмененное бронирование нельзя завершить" };

                booking.Status = "Completed";
                _db.ConferenceRoomBookings.Update(booking);
                await _db.SaveChangesAsync();

                return new OperationResponse { Success = true, Message = "Бронирование успешно завершено" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error completing conference booking (ID: {request.Id})");
                return new OperationResponse { Success = false, Message = ex.Message };
            }
        }

        public override async Task<OperationResponse> DeleteConferenceBooking(
            DeleteConferenceBookingRequest request, ServerCallContext context)
        {
            try
            {
                var booking = await _db.ConferenceRoomBookings.FindAsync(request.Id);
                if (booking == null)
                    return new OperationResponse { Success = false, Message = "Бронирование не найдено" };

                _db.ConferenceRoomBookings.Remove(booking);
                await _db.SaveChangesAsync();

                return new OperationResponse { Success = true, Message = "Бронирование успешно удалено" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting conference booking (ID: {request.Id})");
                return new OperationResponse { Success = false, Message = ex.Message };
            }
        }

        public override async Task<AvailabilityResponse> CheckAvailability(
            CheckAvailabilityRequest request, ServerCallContext context)
        {
            try
            {
                var startTime = DateTime.Parse(request.StartTime, null, System.Globalization.DateTimeStyles.RoundtripKind).ToUniversalTime();
                var endTime = DateTime.Parse(request.EndTime, null, System.Globalization.DateTimeStyles.RoundtripKind).ToUniversalTime();

                var isAvailable = await IsTimeSlotAvailable(
                    startTime,
                    endTime,
                    request.ExcludeBookingId == 0 ? null : request.ExcludeBookingId);

                return new AvailabilityResponse
                {
                    IsAvailable = isAvailable,
                    Message = isAvailable
                        ? "Зал свободен в выбранное время"
                        : "Зал занят в выбранное время"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking conference room availability");
                return new AvailabilityResponse
                {
                    IsAvailable = false,
                    Message = $"Ошибка проверки доступности: {ex.Message}"
                };
            }
        }

        private async Task<bool> IsTimeSlotAvailable(DateTime startTime, DateTime endTime, int? excludeBookingId = null)
        {
            startTime = startTime.ToUniversalTime();
            endTime = endTime.ToUniversalTime();

            var query = _db.ConferenceRoomBookings
                .Where(b => b.Status == "Active" &&
                           ((startTime >= b.StartTime && startTime < b.EndTime) ||
                            (endTime > b.StartTime && endTime <= b.EndTime) ||
                            (startTime <= b.StartTime && endTime >= b.EndTime)));

            if (excludeBookingId.HasValue)
                query = query.Where(b => b.Id != excludeBookingId.Value);

            return !await query.AnyAsync();
        }

        private static ConferenceBooking MapToProtoBooking(ConferenceRoomBooking booking, string clientName) => new()
        {
            Id = booking.Id,
            ClientId = booking.ClientId,
            ClientName = clientName,
            StartTime = booking.StartTime.ToString("o"),
            EndTime = booking.EndTime.ToString("o"),
            GuestsCount = booking.GuestsCount,
            Notes = booking.Notes ?? "",
            Status = booking.Status,
            CreatedAt = booking.CreatedAt.ToString("o")
        };
    }
}