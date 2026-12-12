using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;
using Microsoft.EntityFrameworkCore;

namespace BookingWebAPi.Model
{
    [Index(nameof(Email), IsUnique = true)]
    public class Guest
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Guest name is required")]
        [MaxLength(100, ErrorMessage = "Guest name cannot exceed 100 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        public string Email { get; set; }

        public string? PhoneNumber { get; set; }

        [Required(ErrorMessage = "Registered date is required")]
        public DateTime RegisteredAt { get; set; }


        public List<Booking> Bookings { get; set; }
    }
}
