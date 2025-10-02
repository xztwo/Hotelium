using Xunit;
using Moq;
using HotelServer.RoomControl.Services;
using HotelServer.RoomControl.Data;
using HotelServer.RoomControl.Models;
using Microsoft.EntityFrameworkCore;
using Grpc.Core;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using HotelServer.RoomControl;
using HotelServer.Booking;

namespace HotelServer.Tests
{
    public class RoomServiceTests
    {
        private RoomServiceImpl GetServiceWithDb(List<RoomEntity> rooms = null)
        {
            var options = new DbContextOptionsBuilder<RoomDbContext>()
                .UseInMemoryDatabase(databaseName: "RoomTestDb" + System.Guid.NewGuid())
                .Options;
            var db = new RoomDbContext(options);
            if (rooms != null)
            {
                db.Rooms.AddRange(rooms);
                db.SaveChanges();
            }
            var logger = new Mock<ILogger<RoomServiceImpl>>().Object;
            var bookingClient = new Mock<BookingService.BookingServiceClient>().Object;
            return new RoomServiceImpl(db, bookingClient, logger);
        }

        [Fact]
        public async Task DeleteRoom_NotFound()
        {
            var service = GetServiceWithDb();
            var req = new RoomIdRequest { Id = 1 };
            await Assert.ThrowsAsync<RpcException>(() => service.DeleteRoom(req, null));
        }
    }
} 