using BookingWebAPi.Data;
using BookingWebAPi.DTOs;
using Microsoft.EntityFrameworkCore;

namespace BookingWebAPi.Services
{
    public class RoomTypeService
    {
        private readonly BookingDbContext _context;

        public RoomTypeService(BookingDbContext context)
        {
            _context = context;
        }

        public async Task<ValidationError?> ValidateRoomTypeAsync(RoomTypeSaveDto dto, int? excludedId = null)
        {
            var name = dto.Name.Trim();
            var nameExists = await _context.RoomTypes.AnyAsync(r => r.Name == name && r.Id != excludedId);

            return nameExists ? NameConflict(name) : null;
        }

        public async Task<ValidationError?> ValidateDeleteAsync(int id)
        {
            var hasRooms = await _context.Rooms.AnyAsync(r => r.RoomTypeId == id);

            return hasRooms
                ? new ValidationError(StatusCodes.Status409Conflict, "This room type still has rooms and cannot be deleted.")
                : null;
        }

        public ValidationError NameConflict(string name)
        {
            return new ValidationError(StatusCodes.Status409Conflict, $"A room type named '{name}' already exists.");
        }
    }
}