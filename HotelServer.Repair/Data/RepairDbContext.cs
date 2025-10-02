using HotelServer.Repair.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelServer.Repair.Data
{
    public class RepairDbContext : DbContext
    {
        public RepairDbContext(DbContextOptions<RepairDbContext> options) : base(options)
        {
        }

        public DbSet<RepairRequestModel> RepairRequests { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<RepairRequestModel>(entity =>
            {
                entity.HasKey(r => r.Id);
                entity.Property(r => r.RoomNumber)
                    .IsRequired()
                    .HasMaxLength(10);
                entity.Property(r => r.Description)
                    .IsRequired();
                entity.Property(r => r.Status)
                    .HasMaxLength(20);
            });
        }
    }
}