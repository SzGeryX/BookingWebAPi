using System.ComponentModel.DataAnnotations;

namespace BookingWebAPi.DTOs
{
    public class GuestDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public DateTime RegisteredAt { get; set; }
    }

    public class GuestSaveDto
    {
        [Required(ErrorMessage = "Name is required")]
        [MaxLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Email is not a valid email address")]
        [MaxLength(200, ErrorMessage = "Email cannot exceed 200 characters")]
        public string Email { get; set; } = string.Empty;

        [MaxLength(30, ErrorMessage = "Phone number cannot exceed 30 characters")]
        public string? PhoneNumber { get; set; }
    }

    public class GuestQueryDto
    {
        public string? Search { get; set; }

        [Range(1, 10000)]
        public int Page { get; set; } = 1;

        [Range(1, 100)]
        public int PageSize { get; set; } = 10;

        [RegularExpression("(?i)id|name|email|registered", ErrorMessage = "SortBy must be id, name, email or registered")]
        public string SortBy { get; set; } = "id";

        public bool Descending { get; set; }
    }
}