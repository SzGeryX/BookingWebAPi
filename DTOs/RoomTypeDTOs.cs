using System.ComponentModel.DataAnnotations;

namespace BookingWebAPi.DTOs
{
    public class RoomTypeDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public double PricePerNight { get; set; }
        public string? Description { get; set; }
    }

    public class RoomTypeSaveDto
    {
        [Required(ErrorMessage = "Name is required")]
        [MaxLength(50, ErrorMessage = "Name cannot exceed 50 characters")]
        public string Name { get; set; } = string.Empty;

        [Range(1, 10, ErrorMessage = "Capacity must be between 1 and 10")]
        public int Capacity { get; set; }

        [Range(0, double.MaxValue, MinimumIsExclusive = true, ErrorMessage = "Price per night must be a positive number")]
        public double PricePerNight { get; set; }

        public string? Description { get; set; }
    }

    public class RoomTypeQueryDto
    {
        [Range(1, 10000)]
        public int Page { get; set; } = 1;

        [Range(1, 100)]
        public int PageSize { get; set; } = 10;

        [RegularExpression("(?i)id|name|capacity|price", ErrorMessage = "SortBy must be id, name, capacity or price")]
        public string SortBy { get; set; } = "id";

        public bool Descending { get; set; }
    }
}
