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

        public DbSet<Room> Rooms { get; set; }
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
                e.Property(b => b.Status).HasConversion(s => s.ToText(), t => BookingStatusText.Parse(t));
                e.ToTable(t => t.HasCheckConstraint("CK_Booking_CheckOutDate", "[CheckOutDate] > [CheckInDate]"));
                e.ToTable(t => t.HasCheckConstraint("CK_Booking_NumberOfGuests", "[NumberOfGuests] >= 1"));
                e.ToTable(t => t.HasCheckConstraint("CK_Booking_Status", "[Status] IN ('függő', 'megerősített', 'bejelentkezett', 'kijelentkezett', 'lemondott')"));
                e.ToTable(t => t.HasCheckConstraint("CK_Booking_TotalPrice", "[TotalPrice] >= 0"));
            });

            modelBuilder.Entity<Review>(e =>
            {
                e.ToTable(t => t.HasCheckConstraint("CK_Review_Rating", "[Rating] BETWEEN 1 AND 5"));
            });




            modelBuilder.Entity<RoomType>().HasData(
                new RoomType { Id = 1, Name = "Egyágyas szoba", Capacity = 1, PricePerNight = 10000 },
                new RoomType { Id = 2, Name = "Kétágyas szoba", Capacity = 2, PricePerNight = 15000 },
                new RoomType { Id = 3, Name = "Háromágyas szoba", Capacity = 3, PricePerNight = 20000 }
            );

            modelBuilder.Entity<Room>().HasData(
                new Room { Id = 1, Number = 101, Floor = 1, RoomTypeId = 1, IsActive = true },
                new Room { Id = 2, Number = 102, Floor = 1, RoomTypeId = 2, IsActive = true },
                new Room { Id = 3, Number = 103, Floor = 1, RoomTypeId = 3, IsActive = true },
                new Room { Id = 4, Number = 104, Floor = 1, RoomTypeId = 2, IsActive = true },
                new Room { Id = 5, Number = 105, Floor = 1, RoomTypeId = 3, IsActive = true },
                new Room { Id = 6, Number = 201, Floor = 2, RoomTypeId = 1, IsActive = true },
                new Room { Id = 7, Number = 202, Floor = 2, RoomTypeId = 2, IsActive = true },
                new Room { Id = 8, Number = 203, Floor = 2, RoomTypeId = 3, IsActive = false }
            );

            modelBuilder.Entity<Guest>().HasData(
                new Guest { Id = 1, Name = "John Doe", Email = "john.doe@example.com", PhoneNumber = "123-456-7890", RegisteredAt = new DateTime(2026, 1, 10) },
                new Guest { Id = 2, Name = "Maria Garcia", Email = "maria.garcia@example.com", PhoneNumber = "234-555-0142", RegisteredAt = new DateTime(2026, 1, 22) },
                new Guest { Id = 3, Name = "Liam O'Connor", Email = "liam.oconnor@example.com", PhoneNumber = "345-555-0178", RegisteredAt = new DateTime(2026, 2, 3) },
                new Guest { Id = 4, Name = "Aisha Khan", Email = "aisha.khan@example.com", PhoneNumber = "456-555-0113", RegisteredAt = new DateTime(2026, 2, 18) },
                new Guest { Id = 5, Name = "Kenji Tanaka", Email = "kenji.tanaka@example.com", PhoneNumber = "567-555-0196", RegisteredAt = new DateTime(2026, 3, 5) },
                new Guest { Id = 6, Name = "Sofia Rossi", Email = "sofia.rossi@example.com", PhoneNumber = "678-555-0127", RegisteredAt = new DateTime(2026, 3, 30) },
                new Guest { Id = 7, Name = "David Nowak", Email = "david.nowak@example.com", PhoneNumber = "789-555-0164", RegisteredAt = new DateTime(2026, 4, 12) },
                new Guest { Id = 8, Name = "Emma Johansson", Email = "emma.johansson@example.com", PhoneNumber = "890-555-0135", RegisteredAt = new DateTime(2026, 5, 2) }
            );

            modelBuilder.Entity<Booking>().HasData(
                new Booking { Id = 1, GuestId = 1, RoomId = 1, CheckInDate = new DateTime(2026, 6, 1), CheckOutDate = new DateTime(2026, 6, 5), NumberOfGuests = 1, Status = BookingStatus.CheckedOut, TotalPrice = 40000, CreatedAt = new DateTime(2026, 5, 20) },
                new Booking { Id = 2, GuestId = 2, RoomId = 2, CheckInDate = new DateTime(2026, 7, 2), CheckOutDate = new DateTime(2026, 7, 6), NumberOfGuests = 2, Status = BookingStatus.CheckedOut, TotalPrice = 60000, CreatedAt = new DateTime(2026, 6, 18) },
                new Booking { Id = 3, GuestId = 3, RoomId = 3, CheckInDate = new DateTime(2026, 8, 5), CheckOutDate = new DateTime(2026, 8, 8), NumberOfGuests = 3, Status = BookingStatus.CheckedOut, TotalPrice = 60000, CreatedAt = new DateTime(2026, 7, 25) },
                new Booking { Id = 4, GuestId = 1, RoomId = 4, CheckInDate = new DateTime(2026, 9, 10), CheckOutDate = new DateTime(2026, 9, 12), NumberOfGuests = 2, Status = BookingStatus.CheckedOut, TotalPrice = 30000, CreatedAt = new DateTime(2026, 8, 28) },
                new Booking { Id = 5, GuestId = 1, RoomId = 7, CheckInDate = new DateTime(2026, 10, 18), CheckOutDate = new DateTime(2026, 10, 23), NumberOfGuests = 1, Status = BookingStatus.CheckedOut, TotalPrice = 75000, CreatedAt = new DateTime(2026, 10, 1) },
                new Booking { Id = 6, GuestId = 4, RoomId = 5, CheckInDate = new DateTime(2026, 11, 6), CheckOutDate = new DateTime(2026, 11, 9), NumberOfGuests = 3, Status = BookingStatus.CheckedOut, TotalPrice = 60000, CreatedAt = new DateTime(2026, 10, 20) },
                new Booking { Id = 7, GuestId = 5, RoomId = 5, CheckInDate = new DateTime(2026, 12, 10), CheckOutDate = new DateTime(2026, 12, 20), NumberOfGuests = 3, Status = BookingStatus.CheckedIn, TotalPrice = 200000, CreatedAt = new DateTime(2026, 11, 15) },
                new Booking { Id = 8, GuestId = 6, RoomId = 6, CheckInDate = new DateTime(2026, 12, 11), CheckOutDate = new DateTime(2026, 12, 18), NumberOfGuests = 1, Status = BookingStatus.CheckedIn, TotalPrice = 70000, CreatedAt = new DateTime(2026, 11, 28) },
                new Booking { Id = 9, GuestId = 7, RoomId = 2, CheckInDate = new DateTime(2027, 1, 8), CheckOutDate = new DateTime(2027, 1, 12), NumberOfGuests = 2, Status = BookingStatus.Confirmed, TotalPrice = 60000, CreatedAt = new DateTime(2026, 12, 1) },
                new Booking { Id = 10, GuestId = 8, RoomId = 3, CheckInDate = new DateTime(2027, 2, 1), CheckOutDate = new DateTime(2027, 2, 8), NumberOfGuests = 2, Status = BookingStatus.Confirmed, TotalPrice = 140000, CreatedAt = new DateTime(2026, 12, 3) },
                new Booking { Id = 11, GuestId = 2, RoomId = 4, CheckInDate = new DateTime(2027, 3, 5), CheckOutDate = new DateTime(2027, 3, 7), NumberOfGuests = 1, Status = BookingStatus.Pending, TotalPrice = 30000, CreatedAt = new DateTime(2026, 12, 5) },
                new Booking { Id = 12, GuestId = 3, RoomId = 7, CheckInDate = new DateTime(2027, 4, 10), CheckOutDate = new DateTime(2027, 4, 14), NumberOfGuests = 2, Status = BookingStatus.Pending, TotalPrice = 60000, CreatedAt = new DateTime(2026, 12, 8) },
                new Booking { Id = 13, GuestId = 2, RoomId = 1, CheckInDate = new DateTime(2027, 1, 15), CheckOutDate = new DateTime(2027, 1, 18), NumberOfGuests = 1, Status = BookingStatus.Cancelled, TotalPrice = 30000, CreatedAt = new DateTime(2026, 11, 18) },
                new Booking { Id = 14, GuestId = 5, RoomId = 2, CheckInDate = new DateTime(2026, 11, 20), CheckOutDate = new DateTime(2026, 11, 25), NumberOfGuests = 2, Status = BookingStatus.Cancelled, TotalPrice = 75000, CreatedAt = new DateTime(2026, 10, 19) }
            );

            modelBuilder.Entity<Review>().HasData(
                new Review { Id = 1, BookingId = 1, Rating = 4, Comment = "Tiszta szoba, kedves személyzet.", CreatedAt = new DateTime(2026, 6, 6) },
                new Review { Id = 2, BookingId = 2, Rating = 5, Comment = "Nagyon jól éreztük magunkat.", CreatedAt = new DateTime(2026, 7, 7) },
                new Review { Id = 3, BookingId = 3, Rating = 3, Comment = "A szoba rendben volt, de kicsit zajos.", CreatedAt = new DateTime(2026, 8, 9) },
                new Review { Id = 4, BookingId = 4, Rating = 5, Comment = null, CreatedAt = new DateTime(2026, 9, 13) },
                new Review { Id = 5, BookingId = 5, Rating = 4, Comment = "Kényelmes ágy, jó reggel.", CreatedAt = new DateTime(2026, 10, 24) }
            );

        }
    }
}
