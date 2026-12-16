using System.ComponentModel.DataAnnotations;

namespace BookingWebAPi.DTOs
{
    public class ReviewDto
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class ReviewSaveDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "BookingId is required")]
        public int BookingId { get; set; }

        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5")]
        public int Rating { get; set; }

        [MaxLength(1000, ErrorMessage = "Comment cannot exceed 1000 characters")]
        public string? Comment { get; set; }
    }

    public class ReviewQueryDto
    {
        public int? RoomId { get; set; }

        [Range(1, 5)]
        public int? MinRating { get; set; }

        [Range(1, 10000)]
        public int Page { get; set; } = 1;

        [Range(1, 100)]
        public int PageSize { get; set; } = 10;

        [RegularExpression("(?i)id|rating|created", ErrorMessage = "SortBy must be id, rating or created")]
        public string SortBy { get; set; } = "id";

        public bool Descending { get; set; }
    }
}
