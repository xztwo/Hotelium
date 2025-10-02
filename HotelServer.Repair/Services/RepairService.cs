using Grpc.Core;
using HotelServer.Repair.Data;
using HotelServer.Repair.Models;
using Microsoft.EntityFrameworkCore;
using HotelServer.Cmn;

namespace HotelServer.Repair.Services
{
    public class RepairServiceImpl : RepairService.RepairServiceBase
    {
        private readonly RepairDbContext _db;
        private readonly ILogger<RepairServiceImpl> _logger;

        public RepairServiceImpl(RepairDbContext db, ILogger<RepairServiceImpl> logger)
        {
            _db = db;
            _logger = logger;
        }

        public override async Task<RepairRequestList> GetRepairRequests(
            Empty request, ServerCallContext context)
        {
            var list = new RepairRequestList();
            var requests = await _db.RepairRequests
                .Where(r => !r.Completed)
                .OrderBy(r => r.CreatedAt)
                .ToListAsync();

            list.Requests.AddRange(requests.Select(r => new RepairRequest
            {
                Id = r.Id,
                RoomNumber = r.RoomNumber,
                Description = r.Description,
                Completed = r.Completed
            }));

            return list;
        }

        public override async Task<Ack> CompleteRequest(
            RepairRequestId request, ServerCallContext context)
        {
            var item = await _db.RepairRequests
                .FirstOrDefaultAsync(r => r.Id == request.Id);

            if (item != null)
            {
                item.Completed = true;
                item.Status = "Выполнено";
                await _db.SaveChangesAsync();
                return new Ack { Success = true, Message = "Ремонт выполнен" };
            }

            return new Ack
            {
                Success = false,
                Message = "Заявка на ремонт не найдена"
            };
        }
    }
}