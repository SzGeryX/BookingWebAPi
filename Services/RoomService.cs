using BookingWebAPi.Data;
using BookingWebAPi.DTOs;
using BookingWebAPi.Model;
using Microsoft.EntityFrameworkCore;

namespace BookingWebAPi.Services
{
    public class RoomService
    {
        private readonly BookingDbContext _context;

        public RoomService(BookingDbContext context)
        {
            _context = context;
        }

        public async Task<ValidationError?> ValidateRoomAsync(RoomSaveDto dto, int? excludedId = null)
        {
            if (!await _context.RoomTypes.AnyAsync(rt => rt.Id == dto.RoomTypeId))
            {
                return new ValidationError(StatusCodes.Status400BadRequest, $"Room type with id {dto.RoomTypeId} does not exist.");
            }

            var numberExists = await _context.Rooms.AnyAsync(r => r.Number == dto.Number && r.Id != excludedId);

            return numberExists ? NumberConflict(dto.Number) : null;
        }

        public async Task<ValidationError?> ValidateDeactivationAsync(Room room, RoomSaveDto dto)
        {
            if (!room.IsActive || dto.IsActive)
            {
                return null;
            }

            var today = DateTime.Today;
            var hasOpenBookings = await _context.Bookings.AnyAsync(b =>
                b.RoomId == room.Id &&
                b.Status != BookingStatus.Cancelled &&
                b.Status != BookingStatus.CheckedOut &&
                b.CheckOutDate > today);

            return hasOpenBookings
                ? new ValidationError(StatusCodes.Status409Conflict, "The room has upcoming or running bookings, so it cannot be deactivated.")
                : null;
        }

        public async Task<ValidationError?> ValidateDeleteAsync(int id)
        {
            var hasBookings = await _context.Bookings.AnyAsync(b => b.RoomId == id);

            return hasBookings
                ? new ValidationError(StatusCodes.Status409Conflict, "This room has bookings and cannot be deleted. Deactivate it instead.")
                : null;
        }

        public ValidationError NumberConflict(int number)
        {
            return new ValidationError(StatusCodes.Status409Conflict, $"A room with the number {number} already exists.");
        }
    }
}
