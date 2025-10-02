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

namespace HotelServer.Tests
{
    public class ConfRoomServiceTests
    {
        private ConferenceRoomServiceImpl GetServiceWithDb(List<ConferenceRoomBooking> bookings = null)
        {
            var options = new DbContextOptionsBuilder<BookingDbContext>()
                .UseInMemoryDatabase(databaseName: "ConfRoomTestDb" + System.Guid.NewGuid())
                .Options;
            var db = new BookingDbContext(options);
            if (bookings != null)
            {
                db.ConferenceRoomBookings.AddRange(bookings);
                db.SaveChanges();
            }
            var logger = new Mock<ILogger<ConferenceRoomServiceImpl>>().Object;
            var clientService = new Mock<ClientService.ClientServiceClient>().Object;
            return new ConferenceRoomServiceImpl(db, clientService, logger);
        }

        [Fact]
        public async Task GetConferenceBooking_NotFound()
        {
            var service = GetServiceWithDb();
            var req = new GetConferenceBookingRequest { Id = 1 };
            var resp = await service.GetConferenceBooking(req, null);
            Assert.False(resp.Success);
        }
    }
} 