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
                new Room { Id = 5, Number = 105, Floor = 1, RoomTypeId = 3, IsActive = true }
            );

            modelBuilder.Entity<Guest>().HasData(
                new Guest { Id = 1, Name = "John Doe", Email = "john.doe@example.com", PhoneNumber = "123-456-7890" },
                new Guest { Id = 2, Name = "Maria Garcia", Email = "maria.garcia@example.com", PhoneNumber = "234-555-0142" },
                new Guest { Id = 3, Name = "Liam O'Connor", Email = "liam.oconnor@example.com", PhoneNumber = "345-555-0178" },
                new Guest { Id = 4, Name = "Aisha Khan", Email = "aisha.khan@example.com", PhoneNumber = "456-555-0113" },
                new Guest { Id = 5, Name = "Kenji Tanaka", Email = "kenji.tanaka@example.com", PhoneNumber = "567-555-0196" },
                new Guest { Id = 6, Name = "Sofia Rossi", Email = "sofia.rossi@example.com", PhoneNumber = "678-555-0127" },
                new Guest { Id = 7, Name = "David Nowak", Email = "david.nowak@example.com", PhoneNumber = "789-555-0164" },
                new Guest { Id = 8, Name = "Emma Johansson", Email = "emma.johansson@example.com", PhoneNumber = "890-555-0135" }
            );

            modelBuilder.Entity<Booking>().HasData(
                new Booking { Id = 1, GuestId = 1, RoomId = 1, CheckInDate = new DateTime(2024, 6, 1), CheckOutDate = new DateTime(2024, 6, 5), NumberOfGuests = 1, Status = "megerősített", TotalPrice = 40000, CreatedAt = new DateTime(2024, 5, 20) },
                new Booking { Id = 2, GuestId = 2, RoomId = 2, CheckInDate = new DateTime(2024, 6, 2), CheckOutDate = new DateTime(2024, 6, 6), NumberOfGuests = 2, Status = "kijelentkezett", TotalPrice = 40000, CreatedAt = new DateTime(2024, 5, 18) },
                new Booking { Id = 3, GuestId = 3, RoomId = 3, CheckInDate = new DateTime(2024, 6, 5), CheckOutDate = new DateTime(2024, 6, 8), NumberOfGuests = 1, Status = "kijelentkezett", TotalPrice = 30000, CreatedAt = new DateTime(2024, 5, 25) },
                new Booking { Id = 4, GuestId = 4, RoomId = 4, CheckInDate = new DateTime(2024, 6, 10), CheckOutDate = new DateTime(2024, 6, 12), NumberOfGuests = 2, Status = "lemondott", TotalPrice = 20000, CreatedAt = new DateTime(2024, 5, 28) },
                new Booking { Id = 5, GuestId = 5, RoomId = 5, CheckInDate = new DateTime(2024, 6, 18), CheckOutDate = new DateTime(2024, 6, 23), NumberOfGuests = 3, Status = "bejelentkezett", TotalPrice = 50000, CreatedAt = new DateTime(2024, 6, 1) },
                new Booking { Id = 6, GuestId = 6, RoomId = 1, CheckInDate = new DateTime(2024, 6, 19), CheckOutDate = new DateTime(2024, 6, 22), NumberOfGuests = 1, Status = "bejelentkezett", TotalPrice = 30000, CreatedAt = new DateTime(2024, 6, 3) },
                new Booking { Id = 7, GuestId = 7, RoomId = 2, CheckInDate = new DateTime(2024, 6, 25), CheckOutDate = new DateTime(2024, 6, 29), NumberOfGuests = 2, Status = "megerősített", TotalPrice = 40000, CreatedAt = new DateTime(2024, 6, 8) },
                new Booking { Id = 8, GuestId = 8, RoomId = 3, CheckInDate = new DateTime(2024, 7, 1), CheckOutDate = new DateTime(2024, 7, 8), NumberOfGuests = 2, Status = "megerősített", TotalPrice = 70000, CreatedAt = new DateTime(2024, 6, 10) },
                new Booking { Id = 9, GuestId = 1, RoomId = 4, CheckInDate = new DateTime(2024, 7, 5), CheckOutDate = new DateTime(2024, 7, 7), NumberOfGuests = 1, Status = "függő", TotalPrice = 20000, CreatedAt = new DateTime(2024, 6, 15) },
                new Booking { Id = 10, GuestId = 3, RoomId = 5, CheckInDate = new DateTime(2024, 7, 10), CheckOutDate = new DateTime(2024, 7, 14), NumberOfGuests = 2, Status = "függő", TotalPrice = 40000, CreatedAt = new DateTime(2024, 6, 17) },
                new Booking { Id = 11, GuestId = 2, RoomId = 1, CheckInDate = new DateTime(2024, 7, 15), CheckOutDate = new DateTime(2024, 7, 18), NumberOfGuests = 1, Status = "lemondott", TotalPrice = 30000, CreatedAt = new DateTime(2024, 6, 18) },
                new Booking { Id = 12, GuestId = 5, RoomId = 2, CheckInDate = new DateTime(2024, 7, 20), CheckOutDate = new DateTime(2024, 7, 25), NumberOfGuests = 3, Status = "megerősített", TotalPrice = 50000, CreatedAt = new DateTime(2024, 6, 19) }
            );
        }
    }
}
