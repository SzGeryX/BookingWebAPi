using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;
using Microsoft.EntityFrameworkCore;

namespace BookingWebAPi.Model
{
    [Index(nameof(Name), IsUnique = true)]   
    public class RoomType
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [MaxLength(50, ErrorMessage ="Name cannot exceed 50 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Capacity is required")]
        [Range(1, 10, ErrorMessage = "Capacity must be between 1 and 10")]
        public int Capacity { get; set; }

        [Required(ErrorMessage = "Price per night is required")]
        [Range(0, double.MaxValue, ErrorMessage = "Price per night must be a positive number", MaximumIsExclusive = true)]
        public double PricePerNight { get; set; }

        public string? Description { get; set; }


        public List<Room> Rooms { get; set; }
    }
}
