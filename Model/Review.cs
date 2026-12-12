using System.ComponentModel.DataAnnotations;

namespace BookingWebAPi.Model
{
    public class Review
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Booking id is required")]
        public int BookingId { get; set; }

        [Required(ErrorMessage = "Rating is required")]
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5")]
        public int Rating { get; set; }

        public string? Comment { get; set; }

        [Required(ErrorMessage = "Created at is required")]
        public DateTime CreatedAt { get; set; }


        public Booking Booking { get; set; }
    }
}
