using System.ComponentModel.DataAnnotations;

namespace BookingWebAPi.DTOs
{
    public class RoomDto
    {
        public int Id { get; set; }
        public int Number { get; set; }
        public int Floor { get; set; }
        public int RoomTypeId { get; set; }
        public string RoomTypeName { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public double PricePerNight { get; set; }
        public bool IsActive { get; set; }
    }

    public class RoomSaveDto
    {
        [Range(1, 9999, ErrorMessage = "Room number must be between 1 and 9999")]
        public int Number { get; set; }

        [Range(0, 100, ErrorMessage = "Floor must be between 0 and 100")]
        public int Floor { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Room type id is required")]
        public int RoomTypeId { get; set; }

        public bool IsActive { get; set; } = true;
    }

    public class RoomQueryDto
    {
        public int? RoomTypeId { get; set; }
        public int? Floor { get; set; }
        public bool? IsActive { get; set; }

        [Range(1, 10000)]
        public int Page { get; set; } = 1;

        [Range(1, 100)]
        public int PageSize { get; set; } = 10;

        [RegularExpression("(?i)id|number|floor|price", ErrorMessage = "SortBy must be id, number, floor or price")]
        public string SortBy { get; set; } = "id";

        public bool Descending { get; set; }
    }

    public class AvailableRoomQueryDto : IValidatableObject
    {
        [Required(ErrorMessage = "CheckInDate is required")]
        public DateTime? CheckInDate { get; set; }

        [Required(ErrorMessage = "CheckOutDate is required")]
        public DateTime? CheckOutDate { get; set; }

        [Range(1, 10, ErrorMessage = "Guests must be between 1 and 10")]
        public int Guests { get; set; } = 1;

        [Range(1, 10000)]
        public int Page { get; set; } = 1;

        [Range(1, 100)]
        public int PageSize { get; set; } = 10;

        [RegularExpression("(?i)number|capacity|price", ErrorMessage = "SortBy must be number, capacity or price")]
        public string SortBy { get; set; } = "number";

        public bool Descending { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (CheckInDate.HasValue && CheckOutDate.HasValue && CheckOutDate.Value.Date <= CheckInDate.Value.Date)
            {
                yield return new ValidationResult("CheckOutDate must be after CheckInDate", new[] { nameof(CheckOutDate) });
            }
        }
    }
}