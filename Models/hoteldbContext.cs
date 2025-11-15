using System;
using Microsoft.EntityFrameworkCore;

namespace HotelApp.Models;

public class hoteldbContext : DbContext
{
    public hoteldbContext(DbContextOptions<hoteldbContext> options) : base(options) { }

    public DbSet<Client> Clients { get; set; } = null!;
    public DbSet<Chambre> Chambres { get; set; } = null!;
    public DbSet<Reservation> Reservations { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Client>().ToTable("clients");
        modelBuilder.Entity<Chambre>().ToTable("chambres");
        modelBuilder.Entity<Reservation>().ToTable("reservations");

        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FirstName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.LastName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Email).HasMaxLength(200);
            entity.Property(e => e.Phone).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasColumnType("timestamp");
        });

        modelBuilder.Entity<Chambre>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.RoomNumber).HasMaxLength(20).IsRequired();
            entity.Property(e => e.Type).HasMaxLength(100).IsRequired();
            entity.Property(e => e.PricePerNight).HasColumnType("decimal(10,2)").IsRequired();
            entity.Property(e => e.IsAvailable).HasColumnType("tinyint(1)").HasDefaultValue(true);
            entity.Property(e => e.CreatedAt).HasColumnType("timestamp");
        });

        modelBuilder.Entity<Reservation>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CheckIn).HasColumnType("date").IsRequired();
            entity.Property(e => e.CheckOut).HasColumnType("date").IsRequired();
            entity.Property(e => e.TotalPrice).HasColumnType("decimal(12,2)").IsRequired();
            entity.Property(e => e.CreatedAt).HasColumnType("timestamp");

            entity.HasOne(d => d.Client)
                  .WithMany(p => p.Reservations)
                  .HasForeignKey(d => d.ClientId)
                  .OnDelete(DeleteBehavior.Cascade)
                  .HasConstraintName("fk_res_client");

            entity.HasOne(d => d.Chambre)
                  .WithMany(p => p.Reservations)
                  .HasForeignKey(d => d.ChambreId)
                  .OnDelete(DeleteBehavior.Restrict)
                  .HasConstraintName("fk_res_chambre");
        });
    }
}
