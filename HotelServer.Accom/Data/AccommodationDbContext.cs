using Microsoft.EntityFrameworkCore;
using HotelServer.Accom.Models;

namespace HotelServer.Accom.Data
{
    public class AccommodationDbContext : DbContext
    {
        public AccommodationDbContext(DbContextOptions<AccommodationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Accommodations> Accommodations { get; set; }
        public DbSet<AccommodationClient> AccommodationClients { get; set; }
        public DbSet<AccommodationServiceRecord> AccommodationServiceRecords { get; set; }
        public DbSet<ServiceCatalog> ServiceCatalogs { get; set; }  // <-- Добавлено

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.HasDefaultSchema("accom");

            modelBuilder.Entity<Accommodations>(entity =>
            {
                entity.ToTable("Accommodations");
                entity.HasKey(e => e.Id);

                entity.HasMany(e => e.Clients)
                      .WithOne(c => c.Accommodation)
                      .HasForeignKey(c => c.AccommodationId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(e => e.Services)
                      .WithOne(s => s.Accommodation)
                      .HasForeignKey(s => s.AccommodationId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<AccommodationClient>(entity =>
            {
                entity.ToTable("AccommodationClients");
                entity.HasKey(e => e.Id);
            });

            modelBuilder.Entity<AccommodationServiceRecord>(entity =>
            {
                entity.ToTable("AccommodationServiceRecords");
                entity.HasKey(e => e.Id);

                // Связь с ServiceCatalog
                entity.HasOne(s => s.Service)
                      .WithMany()
                      .HasForeignKey(s => s.ServiceId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<ServiceCatalog>(entity =>
            {
                entity.ToTable("ServiceCatalogs");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Name).IsRequired();
                entity.Property(e => e.Price).HasColumnType("decimal(10,2)");
            });
        }
    }
}
