using BookingWebAPi.Data;
using BookingWebAPi.DTOs;
using BookingWebAPi.Model;
using Microsoft.EntityFrameworkCore;

namespace BookingWebAPi.Services
{
    public class BookingService
    {
        private readonly BookingDbContext _context;

        public BookingService(BookingDbContext context)
        {
            _context = context;
        }

        public async Task<ValidationError?> ValidateBookingAsync(BookingSaveDto dto, int? excludedId = null)
        {
            var checkIn = dto.CheckInDate!.Value.Date;
            var checkOut = dto.CheckOutDate!.Value.Date;

            if (checkOut <= checkIn)
            {
                return Invalid("The check-out date must be later than the check-in date.");
            }

             if (checkIn < DateTime.Today)
            {
                return Invalid("The check-in date cannot be in the past.");
            }

            if (!await _context.Guests.AnyAsync(g => g.Id == dto.GuestId))
            {
                return Invalid($"Guest with id {dto.GuestId} does not exist.");
            }

            var room = await _context.Rooms
                .Where(r => r.Id == dto.RoomId)
                .Select(r => new { r.IsActive, r.RoomType.Capacity })
                .FirstOrDefaultAsync();

            if (room == null)
            {
                return Invalid($"Room with id {dto.RoomId} does not exist.");
            }

            if (!room.IsActive)
            {
                return Invalid("Only active rooms can be booked.");
            }

            if (dto.NumberOfGuests > room.Capacity)
            {
                return Invalid($"The room can accommodate at most {room.Capacity} guests.");
            }

            var overlaps = await _context.Bookings.AnyAsync(b =>
                b.Id != excludedId &&
                b.RoomId == dto.RoomId &&
                b.Status != BookingStatus.Cancelled &&
                b.CheckInDate < checkOut &&
                b.CheckOutDate > checkIn);

            return overlaps ? Conflict("The room is already booked for this period.") : null;
        }

        public ValidationError? ValidateUpdate(Booking booking)
        {
            return booking.Status is BookingStatus.Pending or BookingStatus.Confirmed
                ? null
                : Conflict($"A booking with status '{booking.Status.ToText()}' cannot be modified.");
        }

        public ValidationError? ValidateStatusChange(Booking booking, BookingStatus newStatus)
        {
            bool allowed;

            switch (booking.Status)
            {
                case BookingStatus.Pending:
                    allowed = newStatus is BookingStatus.Confirmed or BookingStatus.Cancelled;
                    break;
                case BookingStatus.Confirmed:
                    allowed = newStatus is BookingStatus.CheckedIn or BookingStatus.Cancelled;
                    break;
                case BookingStatus.CheckedIn:
                    allowed = newStatus == BookingStatus.CheckedOut;
                    break;
                default:
                    allowed = false;
                    break;
            }

            if (!allowed)
            {
                return Conflict($"The status cannot change from '{booking.Status.ToText()}' to '{newStatus.ToText()}'.");
            }

            if (newStatus == BookingStatus.Cancelled && DateTime.Today >= booking.CheckInDate.Date)
            {
                return Conflict("A booking can only be cancelled before the check-in date.");
            }

            return null;
        }

        public ValidationError? ValidateDelete(Booking booking)
        {
            return booking.Status is BookingStatus.Cancelled or BookingStatus.Pending
                ? null
                : Conflict("Only cancelled bookings can be deleted.");
        }

        public async Task<double> CalculateTotalPriceAsync(int roomId, DateTime checkIn, DateTime checkOut)
        {
            var pricePerNight = await _context.Rooms
                .Where(r => r.Id == roomId)
                .Select(r => r.RoomType.PricePerNight)
                .SingleAsync();

            return (checkOut.Date - checkIn.Date).Days * pricePerNight;
        }

        private static ValidationError Invalid(string message)
        {
            return new ValidationError(StatusCodes.Status400BadRequest, message);
        }

        private static ValidationError Conflict(string message)
        {
            return new ValidationError(StatusCodes.Status409Conflict, message);
        }
    }
}
