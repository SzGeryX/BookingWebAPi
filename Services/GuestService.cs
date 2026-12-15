using BookingWebAPi.Data;
using BookingWebAPi.DTOs;
using Microsoft.EntityFrameworkCore;

namespace BookingWebAPi.Services
{
    public class GuestService
    {
        private readonly BookingDbContext _context;

        public GuestService(BookingDbContext context)
        {
            _context = context;
        }

        public async Task<ValidationError?> ValidateGuestAsync(GuestSaveDto dto, int? excludedId = null)
        {
            var email = dto.Email.Trim().ToLower();
            var emailExists = await _context.Guests.AnyAsync(g => g.Email == email && g.Id != excludedId);

            return emailExists ? EmailConflict(email) : null;
        }

        public async Task<ValidationError?> ValidateDeleteAsync(int id)
        {
            var hasBookings = await _context.Bookings.AnyAsync(b => b.GuestId == id);

            return hasBookings
                ? new ValidationError(StatusCodes.Status409Conflict, "This guest has bookings and cannot be deleted.")
                : null;
        }

        public ValidationError EmailConflict(string email)
        {
            return new ValidationError(StatusCodes.Status409Conflict, $"A guest with the email '{email}' already exists.");
        }
    }
}
