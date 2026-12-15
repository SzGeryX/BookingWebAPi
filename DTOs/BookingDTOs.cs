using System.ComponentModel.DataAnnotations;
using BookingWebAPi.Model;

namespace BookingWebAPi.DTOs
{
    public class BookingDto
    {
        public int Id { get; set; }
        public int GuestId { get; set; }
        public int RoomId { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int NumberOfGuests { get; set; }
        public required BookingStatus Status { get; set; }
        public double TotalPrice { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class BookingSaveDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "GuestId is required")]
        public int GuestId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "RoomId is required")]
        public int RoomId { get; set; }

        [Required(ErrorMessage = "Check-in date is required")]
        public DateTime? CheckInDate { get; set; }

        [Required(ErrorMessage = "Check-out date is required")]
        public DateTime? CheckOutDate { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Number of guests must be at least 1")]
        public int NumberOfGuests { get; set; }
    }

    public class BookingQueryDto
    {
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        [EnumDataType(typeof(BookingStatus))]
        public BookingStatus? Status { get; set; }
        public int? GuestId { get; set; }
        public string SortBy { get; set; } = "id";
        public bool Descending { get; set; }

        [Range(1, int.MaxValue)]
        public int Page { get; set; } = 1;

        [Range(1, 100)]
        public int PageSize { get; set; } = 10;
    }

    public class BookingStatusDto
    {
        [Required(ErrorMessage = "Status is required")]
        [EnumDataType(typeof(BookingStatus))]
        public BookingStatus? Status { get; set; }
    }
}
