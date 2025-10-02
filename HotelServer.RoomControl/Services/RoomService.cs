using Grpc.Core;
using HotelServer.RoomControl.Models;
using HotelServer.RoomControl.Data;
using HotelServer.Booking;
using Microsoft.EntityFrameworkCore;
using BookingEmpty = HotelServer.Cmn.Empty;
using RoomEmpty = HotelServer.Cmn.Empty;
using System.Globalization;
using Microsoft.Extensions.Logging;
using GrpcRoom = HotelServer.RoomControl.Room;
using HotelServer.Accommodation;

namespace HotelServer.RoomControl.Services
{
    public class RoomServiceImpl : RoomService.RoomServiceBase
    {
        private readonly RoomDbContext _roomDb;
        private readonly BookingService.BookingServiceClient _bookingClient;
        private readonly AccommodationService.AccommodationServiceClient _accommodationClient;
        private readonly ILogger<RoomServiceImpl> _logger;

        public RoomServiceImpl(
            RoomDbContext roomDb,
            BookingService.BookingServiceClient bookingClient,
            AccommodationService.AccommodationServiceClient accommodationClient,
            ILogger<RoomServiceImpl> logger)
        {
            _roomDb = roomDb;
            _bookingClient = bookingClient;
            _accommodationClient = accommodationClient;
            _logger = logger;
        }

        public override async Task<GrpcRoom> AddRoom(RoomRequest request, ServerCallContext context)
        {
            try
            {
                var room = new RoomEntity
                {
                    RoomNumber = request.RoomNumber.Trim(),
                    Type = request.Type.Trim(),
                    Capacity = request.Capacity,
                    PricePerNight = Convert.ToDecimal(request.PricePerNight)
                };

                await _roomDb.Rooms.AddAsync(room);
                await _roomDb.SaveChangesAsync();

                return new GrpcRoom
                {
                    Id = room.Id,
                    RoomNumber = room.RoomNumber,
                    Type = room.Type,
                    Capacity = room.Capacity,
                    PricePerNight = request.PricePerNight
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in AddRoom");
                throw new RpcException(new Status(StatusCode.Internal, ex.Message));
            }
        }

        public override async Task<RoomEmpty> DeleteRoom(RoomIdRequest request, ServerCallContext context)
        {
            try
            {
                var room = await _roomDb.Rooms.FindAsync(request.Id);
                if (room == null)
                    throw new RpcException(new Status(StatusCode.NotFound, "Room not found"));

                _roomDb.Rooms.Remove(room);
                await _roomDb.SaveChangesAsync();
                return new RoomEmpty();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in DeleteRoom");
                throw new RpcException(new Status(StatusCode.Internal, ex.Message));
            }
        }

        public override async Task<RoomList> GetAllRooms(RoomEmpty request, ServerCallContext context)
        {
            try
            {
                var rooms = await _roomDb.Rooms
                    .AsNoTracking()
                    .OrderBy(r => r.RoomNumber)
                    .ToListAsync();

                var response = new RoomList();
                response.Rooms.AddRange(rooms.Select(r => new GrpcRoom
                {
                    Id = r.Id,
                    RoomNumber = r.RoomNumber,
                    Type = r.Type,
                    Capacity = r.Capacity,
                    PricePerNight = Convert.ToDouble(r.PricePerNight)
                }));

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetAllRooms");
                throw new RpcException(new Status(StatusCode.Internal, ex.Message));
            }
        }
        public override async Task<RoomList> GetAvailableRooms(RoomFilter request, ServerCallContext context)
        {
            try
            {
                if (!DateTime.TryParse(request.CheckIn, out var checkIn) ||
                    !DateTime.TryParse(request.CheckOut, out var checkOut))
                {
                    throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid date format"));
                }

                // Используем только короткое название типа
                var dbRoomType = request.Type;

                // Получаем все бронирования
                var allBookings = await _bookingClient.GetAllBookingsAsync(new BookingEmpty());

                // Получаем все проживания
                var allAccommodations = await _accommodationClient.GetAllAccommodationsAsync(new HotelServer.Cmn.Empty());

                // Получаем все комнаты нужного типа
                var roomsQuery = _roomDb.Rooms.AsQueryable();

                if (!string.IsNullOrEmpty(dbRoomType))
                {
                    roomsQuery = roomsQuery.Where(r => r.Type == dbRoomType);
                }

                var allRooms = await roomsQuery.ToListAsync();

                // Фильтруем занятые номера
                var availableRooms = new List<RoomEntity>();

                foreach (var room in allRooms)
                {
                    var isOccupiedByBooking = allBookings.Bookings
                        .Any(b => b.RoomId == room.Id &&
                               (b.Status == "Active" || b.Status == "Подтверждено") &&
                               DateTime.Parse(b.CheckInDate) < checkOut &&
                               DateTime.Parse(b.CheckOutDate) > checkIn);

                    var isOccupiedByAccommodation = allAccommodations.Accommodations
                        .Any(a => a.RoomNumber.ToString() == room.RoomNumber &&
                               a.Status != "Отменено" &&
                               a.CheckInDate.ToDateTime() < checkOut &&
                               a.PlannedCheckOutDate.ToDateTime() > checkIn);

                    if (!isOccupiedByBooking && !isOccupiedByAccommodation)
                    {
                        availableRooms.Add(room);
                    }
                }

                var response = new RoomList();
                response.Rooms.AddRange(availableRooms.OrderBy(r => r.PricePerNight)
                    .Select(r => new GrpcRoom
                    {
                        Id = r.Id,
                        RoomNumber = r.RoomNumber,
                        Type = r.Type,
                        Capacity = r.Capacity,
                        PricePerNight = Convert.ToDouble(r.PricePerNight)
                    }));

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetAvailableRooms");
                throw new RpcException(new Status(StatusCode.Internal, ex.Message));
            }
        }
    }
}