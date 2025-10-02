using Xunit;
using Moq;
using HotelServer.Cleaning.Services;
using HotelServer.Cleaning.Data;
using HotelServer.Cleaning.Models;
using Microsoft.EntityFrameworkCore;
using Grpc.Core;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using HotelServer.Cleaning;
using HotelServer.Cmn;

namespace HotelServer.Tests
{
    public class CleaningServiceTests
    {
        private CleaningServiceImpl GetServiceWithDb(List<CleanRequest> requests = null)
        {
            var options = new DbContextOptionsBuilder<CleaningDbContext>()
                .UseInMemoryDatabase(databaseName: "CleaningTestDb" + System.Guid.NewGuid())
                .Options;
            var db = new CleaningDbContext(options);
            if (requests != null)
            {
                db.CleanRequests.AddRange(requests);
                db.SaveChanges();
            }
            var logger = new Mock<ILogger<CleaningServiceImpl>>().Object;
            return new CleaningServiceImpl(db, logger);
        }

        [Fact]
        public async Task CompleteRequest_NotFound()
        {
            var service = GetServiceWithDb();
            var req = new CleaningRequestId { Id = 1 };
            var resp = await service.CompleteRequest(req, null);
            Assert.False(resp.Success);
        }
    }
} 