using Xunit;
using Moq;
using HotelServer.Booking.Services;
using HotelServer.Booking.Data;
using HotelServer.Booking.Models;
using Microsoft.EntityFrameworkCore;
using Grpc.Core;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using HotelServer.Booking;
using HotelServer.Client;
using HotelServer.RoomControl;

namespace HotelServer.Tests
{
    public class BookingServiceTests
    {
        private BookingServiceImpl GetServiceWithDb(List<BookingRecord> bookings = null)
        {
            var options = new DbContextOptionsBuilder<BookingDbContext>()
                .UseInMemoryDatabase(databaseName: "BookingTestDb" + System.Guid.NewGuid())
                .Options;
            var db = new BookingDbContext(options);
            if (bookings != null)
            {
                db.BookingRecords.AddRange(bookings);
                db.SaveChanges();
            }
            var logger = new Mock<ILogger<BookingServiceImpl>>().Object;
            var clientService = new Mock<ClientService.ClientServiceClient>().Object;
            var roomService = new Mock<RoomService.RoomServiceClient>().Object;
            return new BookingServiceImpl(db, logger, clientService, roomService);
        }

        [Fact]
        public async Task GetBooking_NotFound()
        {
            var service = GetServiceWithDb();
            var req = new GetBookingRequest { Id = 1 };
            var resp = await service.GetBooking(req, null);
            Assert.False(resp.Success);
        }

        [Fact]
        public async Task DeleteBooking_NotFound()
        {
            var service = GetServiceWithDb();
            var req = new GetBookingRequest { Id = 1 };
            var resp = await service.DeleteBooking(req, null);
            Assert.False(resp.Success);
        }
    }
} 