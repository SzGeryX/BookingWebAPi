using BookingWebAPi.Data;
using BookingWebAPi.DTOs;
using BookingWebAPi.Model;
using Microsoft.EntityFrameworkCore;

namespace BookingWebAPi.Services
{
    public class ReviewService
    {
        private readonly BookingDbContext _context;

        public ReviewService(BookingDbContext context)
        {
            _context = context;
        }

        public async Task<ValidationError?> ValidateReviewAsync(ReviewSaveDto dto)
        {
            var booking = await _context.Bookings.FindAsync(dto.BookingId);

            if (booking == null)
            {
                return new ValidationError(StatusCodes.Status400BadRequest, $"Booking with id {dto.BookingId} does not exist.");
            }

            if (booking.Status != BookingStatus.CheckedOut)
            {
                return new ValidationError(StatusCodes.Status409Conflict, "Only checked out bookings can be reviewed.");
            }

            var alreadyReviewed = await _context.Reviews.AnyAsync(r => r.BookingId == dto.BookingId);

            return alreadyReviewed
                ? new ValidationError(StatusCodes.Status409Conflict, "This booking already has a review.")
                : null;
        }
    }
}
