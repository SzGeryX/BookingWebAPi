using Microsoft.EntityFrameworkCore;
using BookingWebAPi.Model;

namespace BookingWebAPi.Data
{
    public class BookingDbContext : DbContext
    {
        public BookingDbContext(DbContextOptions<BookingDbContext> options) : base(options)
        {

        }
        
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Guest> Guests { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<RoomType> RoomTypes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Room>()
                .HasOne(r => r.RoomType)
                .WithMany(rt => rt.Rooms)
                .HasForeignKey(r => r.RoomTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Guest)
                .WithMany(g => g.Bookings)
                .HasForeignKey(b => b.GuestId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Room)
                .WithMany(r => r.Bookings)
                .HasForeignKey(b => b.RoomId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Review>()
                .HasOne(r => r.Booking)
                .WithOne(b => b.Review)
                .HasForeignKey<Review>(r => r.BookingId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<RoomType>(e =>
            {
                e.ToTable(t => t.HasCheckConstraint("CK_RoomType_Name_Length", "length([Name]) <= 50"));
                e.ToTable(t => t.HasCheckConstraint("CK_RoomType_Capacity", "[Capacity] BETWEEN 1 AND 10"));
                e.ToTable(t => t.HasCheckConstraint("CK_RoomType_PricePerNight", "[PricePerNight] > 0"));
            });

            modelBuilder.Entity<Guest>(e =>
            {
                e.ToTable(t => t.HasCheckConstraint("CK_Guest_Name_Length", "length([Name]) <= 100"));
            });

            modelBuilder.Entity<Booking>(e =>
            {
                e.ToTable(t => t.HasCheckConstraint("CK_Booking_CheckOutDate", "[CheckOutDate] > [CheckInDate]"));
                e.ToTable(t => t.HasCheckConstraint("CK_Booking_NumberOfGuests", "[NumberOfGuests] >= 1"));
                e.ToTable(t => t.HasCheckConstraint("CK_Booking_Status", "[Status] IN ('függő', 'megerősített', 'bejelentkezett', 'kijelentkezett', 'lemondott')"));
                e.ToTable(t => t.HasCheckConstraint("CK_Booking_TotalPrice", "[TotalPrice] >= 0"));
            });

            modelBuilder.Entity<Review>(e =>
            {
                e.ToTable(t => t.HasCheckConstraint("CK_Review_Rating", "[Rating] BETWEEN 1 AND 5"));
            });
        }
    }
}
