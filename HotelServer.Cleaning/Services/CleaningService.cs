using Grpc.Core;
using HotelServer.Cleaning.Data;
using HotelServer.Cleaning.Models;
using Microsoft.EntityFrameworkCore;
using HotelServer.Cmn;

namespace HotelServer.Cleaning.Services
{
    public class CleaningServiceImpl : CleaningService.CleaningServiceBase
    {
        private readonly CleaningDbContext _db;
        private readonly ILogger<CleaningServiceImpl> _logger;

        public CleaningServiceImpl(CleaningDbContext db, ILogger<CleaningServiceImpl> logger)
        {
            _db = db;
            _logger = logger;
        }

        public override async Task<CleaningRequestList> GetCleaningRequests(Empty request, ServerCallContext context)
        {
            var list = new CleaningRequestList();
            var requests = await _db.CleanRequests
                .Where(r => !r.Completed)
                .OrderBy(r => r.CreatedAt)
                .ToListAsync();

            list.Requests.AddRange(requests.Select(r => new CleaningRequest
            {
                Id = r.Id,
                RoomNumber = r.RoomNumber,
                Category = r.Description,
                Completed = r.Completed
            }));

            return list;
        }

        public override async Task<Ack> CompleteRequest(CleaningRequestId request, ServerCallContext context)
        {
            var item = await _db.CleanRequests
                .FirstOrDefaultAsync(r => r.Id == request.Id);

            if (item != null)
            {
                item.Completed = true;
                item.Status = "Выполнено";
                await _db.SaveChangesAsync();
                return new Ack { Success = true, Message = "Заявка выполнена" };
            }

            return new Ack { Success = false, Message = "Заявка не найдена" };
        }
    }
}