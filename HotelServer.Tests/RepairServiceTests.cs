using Xunit;
using Moq;
using HotelServer.Repair.Services;
using HotelServer.Repair.Data;
using HotelServer.Repair.Models;
using Microsoft.EntityFrameworkCore;
using Grpc.Core;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using HotelServer.Repair;
using HotelServer.Cmn;

namespace HotelServer.Tests
{
    public class RepairServiceTests
    {
        private RepairServiceImpl GetServiceWithDb(List<RepairRequestModel> requests = null)
        {
            var options = new DbContextOptionsBuilder<RepairDbContext>()
                .UseInMemoryDatabase(databaseName: "RepairTestDb" + System.Guid.NewGuid())
                .Options;
            var db = new RepairDbContext(options);
            if (requests != null)
            {
                db.RepairRequests.AddRange(requests);
                db.SaveChanges();
            }
            var logger = new Mock<ILogger<RepairServiceImpl>>().Object;
            return new RepairServiceImpl(db, logger);
        }

        [Fact]
        public async Task CompleteRequest_NotFound()
        {
            var service = GetServiceWithDb();
            var req = new RepairRequestId { Id = 1 };
            var resp = await service.CompleteRequest(req, null);
            Assert.False(resp.Success);
        }
    }
} 