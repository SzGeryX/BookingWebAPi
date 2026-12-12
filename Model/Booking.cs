using System.ComponentModel.DataAnnotations;

namespace BookingWebAPi.Model
{
    public class Booking
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "GuestId is required")]
        public int GuestId { get; set; }

        [Required(ErrorMessage = "RoomId is required")]
        public int RoomId { get; set; }

        [Required(ErrorMessage = "Check-in date is required")]
        public DateTime CheckInDate { get; set; }

        [Required(ErrorMessage = "Check-out date is required")]
        public DateTime CheckOutDate { get; set; }

        [Required(ErrorMessage = "Number of guests is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Number of guests must be greater than 1")]
        public int NumberOfGuests { get; set; }

        [Required(ErrorMessage = "Status is required")]
        [AllowedValues(["függő", "megerősített", "bejelentkezett", "kijelentkezett", "lemondott"])]
        public string Status { get; set; }

        [Required(ErrorMessage = "Total price is required")]
        [Range(0, double.MaxValue, ErrorMessage = "Total price must be a positive number")]
        public double TotalPrice { get; set; }

        [Required(ErrorMessage = "Created at is required")]
        public DateTime CreatedAt { get; set; }


        public Guest Guest { get; set; }
        public Room Room { get; set; }
        public Review? Review { get; set; }
    }
}
