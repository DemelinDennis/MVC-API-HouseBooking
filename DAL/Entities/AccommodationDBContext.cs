using System;
using System.Collections.Generic;
using DAL.Security;
using DAL.Seeding;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace DAL.Entities
{
    public partial class AccommodationDBContext : IdentityDbContext<ApplicationUser>
    {
        public AccommodationDBContext()
        {
        }

        public AccommodationDBContext(DbContextOptions<AccommodationDBContext> options)
            : base(options)
        {
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=AccommodationDB;Trusted_Connection=True;");       
        }

        public virtual DbSet<Accommodation> Accommodations { get; set; } = null!;
        public virtual DbSet<AccommodationType> AccommodationTypes { get; set; } = null!;
        public virtual DbSet<Booking> Bookings { get; set; } = null!;
        public virtual DbSet<Option> Options { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Accommodation>(entity =>
            {
                entity.ToTable("Accommodation");

                entity.HasOne(d => d.AccommodationType)
                    .WithMany(p => p.Accommodations)
                    .HasForeignKey(d => d.AccommodationTypeId);
            });

            modelBuilder.Entity<AccommodationType>(entity =>
            {
                entity.ToTable("AccommodationType");

                entity.Property(e => e.ImageUrl).HasDefaultValueSql("(N'')");
            });

            modelBuilder.Entity<Booking>(entity =>
            {
                entity.ToTable("Booking");

                entity.HasOne(d => d.Accommodation)
                    .WithMany(p => p.Bookings)
                    .HasForeignKey(d => d.AccommodationId);

                entity.HasMany(d => d.Options)
                    .WithMany(p => p.Bookings)
                    .UsingEntity<Dictionary<string, object>>(
                        "BookingOption",
                        l => l.HasOne<Option>().WithMany().HasForeignKey("OptionsId"),
                        r => r.HasOne<Booking>().WithMany().HasForeignKey("BookingId"),
                        j =>
                        {
                            j.HasKey("BookingId", "OptionsId");

                            j.ToTable("BookingOption");
                        });
            });

            modelBuilder.Entity<Option>(entity =>
            {
                entity.ToTable("Option");
            });
            OnModelCreatingPartial(modelBuilder);
            OptionSeeding.Seed(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
