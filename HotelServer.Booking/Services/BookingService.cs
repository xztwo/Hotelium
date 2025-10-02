using Grpc.Core;
using HotelServer.Booking.Data;
using HotelServer.Booking.Models;
using HotelServer.Client;
using HotelServer.RoomControl;
using Microsoft.EntityFrameworkCore;
using HotelServer.Cmn;
using BookingEmpty = HotelServer.Cmn.Empty;
using RoomEmpty = HotelServer.Cmn.Empty;

namespace HotelServer.Booking.Services
{
    public class BookingServiceImpl : BookingService.BookingServiceBase
    {
        private readonly BookingDbContext _db;
        private readonly ILogger<BookingServiceImpl> _logger;
        private readonly ClientService.ClientServiceClient _clientService;
        private readonly RoomService.RoomServiceClient _roomService;

        public BookingServiceImpl(
            BookingDbContext db,
            ILogger<BookingServiceImpl> logger,
            ClientService.ClientServiceClient clientService,
            RoomService.RoomServiceClient roomService)
        {
            _db = db;
            _logger = logger;
            _clientService = clientService;
            _roomService = roomService;
        }

        public override async Task<BookingResponse> CreateBooking(BookingRequest request, ServerCallContext context)
        {
            try
            {
                var clientResponse = await _clientService.GetClientAsync(new GetClientRequest { Id = request.ClientId });
                if (!clientResponse.Success)
                    return new BookingResponse { Success = false, Message = "Клиент не найден" };

                var roomResponse = await _roomService.GetAllRoomsAsync(new RoomEmpty());
                var room = roomResponse.Rooms.FirstOrDefault(r => r.RoomNumber == request.RoomNumber);
                if (room == null)
                    return new BookingResponse { Success = false, Message = "Номер не найден" };

                var booking = new BookingRecord
                {
                    ClientId = request.ClientId,
                    CheckInDate = DateTime.SpecifyKind(DateTime.Parse(request.CheckInDate), DateTimeKind.Utc).ToUniversalTime(),
                    CheckOutDate = DateTime.SpecifyKind(DateTime.Parse(request.CheckOutDate), DateTimeKind.Utc).ToUniversalTime(),
                    NumOfGuests = request.NumOfGuests,
                    Status = request.Status,
                    RoomId = room.Id
                };

                await _db.BookingRecords.AddAsync(booking);
                await _db.SaveChangesAsync();

                return new BookingResponse
                {
                    Success = true,
                    Message = "Бронирование создано",
                    Booking = MapToProtoBooking(booking, room, clientResponse.FullName)
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CreateBooking error");
                return new BookingResponse { Success = false, Message = ex.Message };
            }
        }

        public override async Task<BookingResponse> GetBooking(GetBookingRequest request, ServerCallContext context)
        {
            try
            {
                
                var booking = await _db.BookingRecords.FirstOrDefaultAsync(b => b.Id == request.Id);
                if (booking == null)
                    return new BookingResponse { Success = false, Message = "Бронирование не найдено" };

                var roomResponse = await _roomService.GetAllRoomsAsync(new RoomEmpty());
                var room = roomResponse.Rooms.FirstOrDefault(r => r.Id == booking.RoomId);
                var clientResponse = await _clientService.GetClientAsync(new GetClientRequest { Id = booking.ClientId });

                return new BookingResponse
                {
                    Success = true,
                    Booking = MapToProtoBooking(booking, room, clientResponse.FullName)
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetBooking error");
                return new BookingResponse { Success = false, Message = ex.Message };
            }
        }

        public override async Task<BookingListResponse> GetAllBookings(BookingEmpty request, ServerCallContext context)
        {
            Console.WriteLine("GetAllBookings called");
            var response = new BookingListResponse();
            try
            {
                var bookings = await _db.BookingRecords.ToListAsync();

                // Получаем все комнаты
                Dictionary<int, Room> roomDict = new();
                try
                {
                    var roomResponse = await _roomService.GetAllRoomsAsync(new RoomEmpty());
                    roomDict = roomResponse.Rooms.ToDictionary(r => r.Id, r => r);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Ошибка при получении комнат");
                }

                // Получаем всех клиентов
                Dictionary<int, string> clientDict = new();
                try
                {
                    var clientsResponse = await _clientService.GetAllClientsAsync(new Empty());
                    clientDict = clientsResponse.Clients.ToDictionary(c => c.Id, c => $"{c.LastName} {c.FirstName} {c.MiddleName}".Trim());
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Ошибка при получении клиентов");
                }

                foreach (var booking in bookings)
                {
                    try
                    {
                        Room room = null;
                        string clientName = null;
                        roomDict.TryGetValue(booking.RoomId, out room);
                        clientDict.TryGetValue(booking.ClientId, out clientName);
                        response.Bookings.Add(MapToProtoBooking(
                            booking,
                            room,
                            clientName ?? "Неизвестный клиент"
                        ));
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"Ошибка обработки bookingId={booking.Id}");
                    }
                }

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetAllBookings error (outer)");
                // Возвращаем пустой список, но не кидаем исключение наружу
                return response;
            }
        }

        public override async Task<BookingResponse> UpdateBooking(UpdateBookingRequest request, ServerCallContext context)
        {
            try
            {
                var booking = await _db.BookingRecords.FindAsync(request.Id);
                if (booking == null)
                    return new BookingResponse { Success = false, Message = "Бронирование не найдено" };

                booking.CheckInDate = DateTime.SpecifyKind(DateTime.Parse(request.CheckInDate), DateTimeKind.Utc).ToUniversalTime();
                booking.CheckOutDate = DateTime.SpecifyKind(DateTime.Parse(request.CheckOutDate), DateTimeKind.Utc).ToUniversalTime();
                booking.NumOfGuests = request.NumOfGuests;
                booking.Status = request.Status;
                booking.RoomId = request.RoomId;

                await _db.SaveChangesAsync();

                var roomResponse = await _roomService.GetAllRoomsAsync(new RoomEmpty());
                var room = roomResponse.Rooms.FirstOrDefault(r => r.Id == booking.RoomId);
                var clientResponse = await _clientService.GetClientAsync(new GetClientRequest { Id = booking.ClientId });

                return new BookingResponse
                {
                    Success = true,
                    Message = "Бронирование обновлено",
                    Booking = MapToProtoBooking(booking, room, clientResponse.FullName)
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"UpdateBooking error (ID: {request.Id})");
                return new BookingResponse { Success = false, Message = ex.Message };
            }
        }

        public override async Task<Ack> DeleteBooking(GetBookingRequest request, ServerCallContext context)
        {
            try
            {
                var booking = await _db.BookingRecords.FindAsync(request.Id);
                if (booking == null)
                    return new Ack { Success = false, Message = "Бронирование не найдено" };

                _db.BookingRecords.Remove(booking);
                await _db.SaveChangesAsync();

                return new Ack { Success = true, Message = "Бронирование удалено" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"DeleteBooking error (ID: {request.Id})");
                return new Ack { Success = false, Message = ex.Message };
            }
        }
        private static Booking MapToProtoBooking(BookingRecord record, Room room, string clientName = "Неизвестный клиент") => new()
        {
            Id = record.Id,
            ClientId = record.ClientId,
            ClientName = clientName,
            CheckInDate = record.CheckInDate.ToString("yyyy-MM-dd"),
            CheckOutDate = record.CheckOutDate.ToString("yyyy-MM-dd"),
            NumOfGuests = record.NumOfGuests,
            Status = record.Status,
            RoomId = record.RoomId,
            RoomNumber = room?.RoomNumber ?? "",
            RoomType = room?.Type ?? ""
        };

        public override async Task<FreeDatesResponse> GetFreeDates(FreeDatesRequest request, ServerCallContext context)
        {
            var response = new FreeDatesResponse();

            try
            {
                var bookings = await _db.BookingRecords
                    .Where(b => b.RoomId == request.RoomId)
                    .ToListAsync();

                var bookedDates = new HashSet<string>();
                foreach (var booking in bookings)
                {
                    var checkIn = booking.CheckInDate;
                    var checkOut = booking.CheckOutDate;
                    for (var date = checkIn.Date; date < checkOut.Date; date = date.AddDays(1))
                    {
                        bookedDates.Add(date.ToString("yyyy-MM-dd"));
                    }
                }

                var today = DateTime.Today;
                var daysInMonth = DateTime.DaysInMonth(today.Year, today.Month);

                for (int i = 1; i <= daysInMonth; i++)
                {
                    var date = new DateTime(today.Year, today.Month, i).ToString("yyyy-MM-dd");
                    if (!bookedDates.Contains(date))
                        response.FreeDates.Add(date);
                }

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении свободных дат");
                throw new RpcException(new Status(StatusCode.Internal, "Ошибка на сервере"));
            }
        }
    }
}
