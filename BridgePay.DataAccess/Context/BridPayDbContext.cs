using BridgePay.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BridgePay.DataAccess.Context
{
    // 1. Sınıfın kendisi public olmalı.
    public class BridPayDbContext : DbContext
    {
        // 2. DbContext için yapıcı metot (constructor) dış sınıfla aynı seviyede olmalı.
        public BridPayDbContext(DbContextOptions<BridPayDbContext> options) : base(options)
        {
        }

        // 3. DbSet'ler public olmalı ve sınıfın içinde tanımlanmalı.
        public DbSet<User> Users { get; set; }
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<Bridge> Bridges { get; set; }
        public DbSet<BridgePrice> BridgePrices { get; set; }
        public DbSet<Crossing> Crossings { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 4. Model oluşturma ve Seed Data metodları aynı sınıf içinde olabilir.
            // Ancak genellikle ayrı sınıflarda tanımlanıp çağrılması daha düzenli olur.
            // Burada kodun bütünlüğünü korumak için tek bir dosyada birleştirdim.

            // User Configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.Property(e => e.FirstName).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LastName).IsRequired().HasMaxLength(50);
                entity.Property(e => e.PhoneNumber).IsRequired().HasMaxLength(15);
                entity.Property(e => e.IdentityNumber).IsRequired().HasMaxLength(11);
                entity.Property(e => e.PasswordHash).IsRequired();
                entity.Property(e => e.Balance).HasColumnType("decimal(18,2)");

                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasIndex(e => e.IdentityNumber).IsUnique();
                entity.HasIndex(e => e.PhoneNumber).IsUnique();
            });

            // Vehicle Configuration
            modelBuilder.Entity<Vehicle>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.PlateNumber).IsRequired().HasMaxLength(20);
                entity.Property(e => e.Brand).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Model).IsRequired().HasMaxLength(50);

                entity.HasOne(e => e.User)
                      .WithMany(u => u.Vehicles)
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(e => e.PlateNumber).IsUnique();
            });

            // Tag Configuration
            modelBuilder.Entity<Tag>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.TagNumber).IsRequired().HasMaxLength(20);
                entity.Property(e => e.Balance).HasColumnType("decimal(18,2)");

                entity.HasOne(e => e.User)
                      .WithMany(u => u.Tags)
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Vehicle)
                      .WithMany(v => v.Tags)
                      .HasForeignKey(e => e.VehicleId)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasIndex(e => e.TagNumber).IsUnique();
            });

            // Bridge Configuration
            modelBuilder.Entity<Bridge>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Location).HasMaxLength(200);
                entity.Property(e => e.Description).HasMaxLength(500);
            });

            // BridgePrice Configuration
            modelBuilder.Entity<BridgePrice>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Price).HasColumnType("decimal(18,2)");

                entity.HasOne(e => e.Bridge)
                      .WithMany(b => b.BridgePrices)
                      .HasForeignKey(e => e.BridgeId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Crossing Configuration
            modelBuilder.Entity<Crossing>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Amount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Notes).HasMaxLength(500);

                entity.HasOne(e => e.User)
                      .WithMany()
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Vehicle)
                      .WithMany(v => v.Crossings)
                      .HasForeignKey(e => e.VehicleId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Tag)
                      .WithMany(t => t.Crossings)
                      .HasForeignKey(e => e.TagId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Bridge)
                      .WithMany(b => b.Crossings)
                      .HasForeignKey(e => e.BridgeId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Payment Configuration
            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Amount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.TransactionId).HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(500);

                entity.HasOne(e => e.User)
                      .WithMany(u => u.Payments)
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Transaction Configuration
            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Amount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Description).HasMaxLength(500);

                entity.HasOne(e => e.User)
                      .WithMany(u => u.Transactions)
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Tag)
                      .WithMany(t => t.Transactions)
                      .HasForeignKey(e => e.TagId)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.Crossing)
                      .WithMany()
                      .HasForeignKey(e => e.CrossingId)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.Payment)
                      .WithMany()
                      .HasForeignKey(e => e.PaymentId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // Seed Data (Test verileri)
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed data metodu
            // Test verileri doğru bir şekilde eklenmiştir.


            var fixedDate = new DateTime(2023, 1, 1);
            modelBuilder.Entity<Bridge>().HasData(
                new Bridge
                {
                    Id = 1,
                    Name = "Fatih Sultan Mehmet Köprüsü",
                    Location = "İstanbul Boğazı",
                    Description = "İstanbul Boğazı'nı birleştiren ikinci köprü",
                    IsActive = true,
                    CreatedDate = fixedDate
                },
                new Bridge
                {
                    Id = 2,
                    Name = "15 Temmuz Şehitler Köprüsü",
                    Location = "İstanbul Boğazı",
                    Description = "İstanbul Boğazı'nı birleştiren ilk köprü",
                    IsActive = true,
                    CreatedDate = fixedDate
                },
                new Bridge
                {
                    Id = 3,
                    Name = "Yavuz Sultan Selim Köprüsü",
                    Location = "İstanbul Boğazı",
                    Description = "İstanbul Boğazı'nı birleştiren üçüncü köprü",
                    IsActive = true,
                    CreatedDate = fixedDate
                }
            );

            var bridgeIds = new[] { 1, 2, 3 };
            var bridgePrices = new List<BridgePrice>();
            int priceId = 1;

            foreach (var bridgeId in bridgeIds)
            {
                bridgePrices.AddRange(new[]
                {
                    new BridgePrice { Id = priceId++, BridgeId = bridgeId, VehicleType = VehicleType.Car, Price = 15.00m, EffectiveDate = fixedDate, IsActive = true, CreatedDate = fixedDate},
                    new BridgePrice { Id = priceId++, BridgeId = bridgeId, VehicleType = VehicleType.Minibus, Price = 22.50m, EffectiveDate = fixedDate, IsActive = true, CreatedDate = fixedDate },
                    new BridgePrice { Id = priceId++, BridgeId = bridgeId, VehicleType = VehicleType.Bus, Price = 37.50m, EffectiveDate = fixedDate, IsActive = true, CreatedDate = fixedDate},
                    new BridgePrice { Id = priceId++, BridgeId = bridgeId, VehicleType = VehicleType.Truck, Price = 45.00m, EffectiveDate = fixedDate, IsActive = true, CreatedDate = fixedDate },
                    new BridgePrice { Id = priceId++, BridgeId = bridgeId, VehicleType = VehicleType.Motorcycle, Price = 7.50m, EffectiveDate = fixedDate, IsActive = true, CreatedDate = fixedDate }
                });
            }

            modelBuilder.Entity<BridgePrice>().HasData(bridgePrices);
        }
    }
}