using System.Collections.Generic;
using System.Reflection.Emit;
using HotelServer.Client.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelServer.Client.Data
{
    public class ClientDbContext : DbContext
    {
        public ClientDbContext(DbContextOptions<ClientDbContext> options) : base(options) { }
        public DbSet<Clients> Clients { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Clients>(entity =>
            {
                // entity.HasIndex(c => new { c.PassportSeries, c.PassportNumber }).IsUnique();
                entity.Property(c => c.LastName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(c => c.FirstName)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(c => c.MiddleName)
                    .HasMaxLength(50);

                entity.Property(c => c.Phone)
                    .IsRequired()
                    .HasMaxLength(18);

                entity.Property(c => c.PassportSeries)
                    .HasMaxLength(4);

                entity.Property(c => c.PassportNumber)
                    .HasMaxLength(6);

                entity.Property(c => c.Email)
                    .HasMaxLength(100);
            });
        }
    }
}