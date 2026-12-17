using System.ComponentModel.DataAnnotations;

namespace BookingWebAPi.DTOs
{
    public class PeriodQueryDto : IValidatableObject
    {
        [Required(ErrorMessage = "From is required")]
        public DateTime? From { get; set; }

        [Required(ErrorMessage = "To is required")]
        public DateTime? To { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (From.HasValue && To.HasValue && To.Value.Date <= From.Value.Date)
            {
                yield return new ValidationResult("To must be after From", new[] { nameof(To) });
            }
        }
    }

    public class TopGuestQueryDto
    {
        [Range(1, 50, ErrorMessage = "Top must be between 1 and 50")]
        public int Top { get; set; } = 5;
    }

    public class RoomTypeOccupancyDto
    {
        public int RoomTypeId { get; set; }
        public string RoomTypeName { get; set; } = string.Empty;
        public int ActiveRoomCount { get; set; }
        public int BookingCount { get; set; }
        public double BookedNights { get; set; }
        public double OccupancyPercent { get; set; }
    }

    public class RoomTypeBookingStats
    {
        public int RoomTypeId { get; set; }
        public int BookingCount { get; set; }
        public double BookedNights { get; set; }
    }

    public class MonthlyRevenueDto
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public int BookingCount { get; set; }
        public double Revenue { get; set; }
    }

    public class RoomRatingDto
    {
        public int RoomId { get; set; }
        public int RoomNumber { get; set; }
        public int ReviewCount { get; set; }
        public double AverageRating { get; set; }
    }

    public class TopGuestDto
    {
        public int GuestId { get; set; }
        public string GuestName { get; set; } = string.Empty;
        public int BookingCount { get; set; }
        public double TotalSpent { get; set; }
    }
}
