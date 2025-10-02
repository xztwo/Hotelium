using System.Collections.Generic;
using System.Reflection.Emit;
using HotelServer.Cleaning.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelServer.Cleaning.Data
{
    public class CleaningDbContext : DbContext
    {
        public CleaningDbContext(DbContextOptions<CleaningDbContext> options) : base(options)
        {
        }
        public DbSet<CleanRequest> CleanRequests { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CleanRequest>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.RoomNumber)
                    .IsRequired()
                    .HasMaxLength(10);
                entity.Property(c => c.Description)
                    .IsRequired();
                entity.Property(c => c.Status)
                    .HasMaxLength(20);
            });
        }
    }
}