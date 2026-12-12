using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace BookingWebAPi.Model
{
    [Index(nameof(Number), IsUnique = true)]
    public class Room
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Room number is required")]
        public int Number { get; set; }

        [Required(ErrorMessage = "Floor number is required")]
        public int Floor { get; set; }

        [Required(ErrorMessage = "Room type is required")]
        public int RoomTypeId { get; set; }

        [Required(ErrorMessage = "Active status is required")]
        public bool IsActive { get; set; }


        public RoomType RoomType { get; set; }
        public List<Booking> Bookings { get; set; }
    }
}
