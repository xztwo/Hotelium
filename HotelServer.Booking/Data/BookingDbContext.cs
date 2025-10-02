using HotelServer.Booking.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelServer.Booking.Data
{
    public class BookingDbContext : DbContext
    {
        public BookingDbContext(DbContextOptions<BookingDbContext> options)
            : base(options)
        {
        }

        public DbSet<BookingRecord> BookingRecords { get; set; }
        public DbSet<ConferenceRoomBooking> ConferenceRoomBookings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<BookingRecord>(entity =>
            {
                entity.HasKey(b => b.Id);

                // Обязательные поля с ограничениями длины
                entity.Property(b => b.ClientId)
                    .IsRequired();

                entity.Property(b => b.CheckInDate)
                    .IsRequired();

                entity.Property(b => b.CheckOutDate)
                    .IsRequired();

                // Индекс для ClientId для быстрого поиска
                entity.HasIndex(b => b.ClientId)
                    .HasDatabaseName("IX_BookingRecords_ClientId");
            });


            modelBuilder.Entity<ConferenceRoomBooking>(entity =>
            {
                entity.ToTable("ConferenceRoomBookings", "conf"); // Указываем схему

                entity.HasKey(c => c.Id);

                entity.Property(c => c.ClientId).IsRequired();
                entity.Property(c => c.StartTime).IsRequired();
                entity.Property(c => c.EndTime).IsRequired();
                entity.Property(c => c.GuestsCount).IsRequired();
                entity.Property(c => c.Status).IsRequired().HasMaxLength(20);

                entity.HasIndex(c => c.ClientId);
                entity.HasIndex(c => c.StartTime);
                entity.HasIndex(c => c.EndTime);

                entity.Property(e => e.StartTime)
                    .HasColumnType("timestamp with time zone");

                entity.Property(e => e.EndTime)
                    .HasColumnType("timestamp with time zone");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("timestamp with time zone")
                    .HasDefaultValueSql("now() at time zone 'utc'");
            });
        }
    }
}