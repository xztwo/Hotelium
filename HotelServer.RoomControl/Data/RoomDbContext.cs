using Microsoft.EntityFrameworkCore;
using HotelServer.RoomControl.Models;

namespace HotelServer.RoomControl.Data
{
    public class RoomDbContext : DbContext
    {
        public RoomDbContext(DbContextOptions<RoomDbContext> options) : base(options) { }

        public DbSet<RoomEntity> Rooms { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<RoomEntity>(entity =>
            {
                entity.HasKey(r => r.Id);

                entity.Property(r => r.RoomNumber)
                    .IsRequired()
                    .HasMaxLength(10);

                entity.Property(r => r.Type)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(r => r.Capacity)
                    .IsRequired();

                entity.Property(r => r.PricePerNight)
                    .IsRequired()
                    .HasColumnType("decimal(18,2)");
            });
        }
    }
}
