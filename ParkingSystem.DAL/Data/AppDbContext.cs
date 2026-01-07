using Microsoft.EntityFrameworkCore;
using ParkingSystem.DAL.Models;

namespace ParkingSystem.DAL.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<ParkingSlot> ParkingSlots { get; set; }
        public DbSet<Fine> Fines { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Booking <-> Payment (One-to-One)

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Payment)
                .WithOne(p => p.Booking)
                .HasForeignKey<Payment>(p => p.BookingId)
                .IsRequired(false); // Payment اختياري

            // Booking <-> ParkingSlot (Many-to-One)
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.ParkingSlot)
                .WithMany(p => p.Bookings)
                .HasForeignKey(b => b.ParkingSlotId);

            // Fine <-> ParkingSlot (Many-to-One)
            modelBuilder.Entity<Fine>()
                .HasOne(f => f.ParkingSlot)
                .WithMany(p => p.Fines)
                .HasForeignKey(f => f.ParkingSlotId);

            // RowVersion for concurrency
            modelBuilder.Entity<Booking>()
                .Property(b => b.RowVersion)
                .IsRowVersion();
        }
    }
}
