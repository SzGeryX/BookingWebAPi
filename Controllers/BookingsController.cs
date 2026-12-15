using BookingWebAPi.Data;
using BookingWebAPi.DTOs;
using BookingWebAPi.Model;
using BookingWebAPi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookingWebAPi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        private readonly BookingDbContext _context;
        private readonly BookingService _bookingService;

        public BookingsController(BookingDbContext context, BookingService bookingService)
        {
            _context = context;
            _bookingService = bookingService;
        }

        // GET: api/Bookings
        [HttpGet]
        public async Task<ActionResult<PagedResultDto<BookingDto>>> GetBookings([FromQuery] BookingQueryDto query)
        {
            var bookings = Filter(_context.Bookings.AsNoTracking(), query);
            var totalCount = await bookings.CountAsync();

            var items = await Sort(bookings, query.SortBy, query.Descending)
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(b => ToDto(b))
                .ToListAsync();

            return new PagedResultDto<BookingDto>
            {
                Items = items,
                TotalCount = totalCount,
                Page = query.Page,
                PageSize = query.PageSize
            };
        }

        // GET: api/Bookings/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<BookingDto>> GetBooking(int id)
        {
            var booking = await _context.Bookings
                .Where(b => b.Id == id)
                .Select(b => ToDto(b))
                .FirstOrDefaultAsync();

            if (booking == null)
            {
                return BookingNotFound(id);
            }

            return booking;
        }

        // POST: api/Bookings
        [HttpPost]
        public async Task<ActionResult<BookingDto>> CreateBooking(BookingSaveDto dto)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            var error = await _bookingService.ValidateBookingAsync(dto);

            if (error != null)
            {
                return ValidationProblemResult(error);
            }

            var booking = new Booking
            {
                Status = BookingStatus.Pending,
                CreatedAt = DateTime.Now
            };
            Apply(dto, booking);
            booking.TotalPrice = await _bookingService.CalculateTotalPriceAsync(booking.RoomId, booking.CheckInDate, booking.CheckOutDate);

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return CreatedAtAction(nameof(GetBooking), new { id = booking.Id }, ToDto(booking));
        }

        // PUT: api/Bookings/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateBooking(int id, BookingSaveDto dto)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            var booking = await _context.Bookings.FindAsync(id);

            if (booking == null)
            {
                return BookingNotFound(id);
            }

            var error = _bookingService.ValidateUpdate(booking)
                ?? await _bookingService.ValidateBookingAsync(dto, id);

            if (error != null)
            {
                return ValidationProblemResult(error);
            }

            var priceChanged = booking.RoomId != dto.RoomId
                || booking.CheckInDate != dto.CheckInDate!.Value.Date
                || booking.CheckOutDate != dto.CheckOutDate!.Value.Date;

            Apply(dto, booking);

            if (priceChanged)
            {
                booking.TotalPrice = await _bookingService.CalculateTotalPriceAsync(booking.RoomId, booking.CheckInDate, booking.CheckOutDate);
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return NoContent();
        }

        // PATCH: api/Bookings/5/status
        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> UpdateBookingStatus(int id, BookingStatusDto dto)
        {
            var booking = await _context.Bookings.FindAsync(id);

            if (booking == null)
            {
                return BookingNotFound(id);
            }

            var error = _bookingService.ValidateStatusChange(booking, dto.Status!.Value);

            if (error != null)
            {
                return ValidationProblemResult(error);
            }

            booking.Status = dto.Status.Value;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Bookings/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteBooking(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);

            if (booking == null)
            {
                return BookingNotFound(id);
            }

            var error = _bookingService.ValidateDelete(booking);

            if (error != null)
            {
                return ValidationProblemResult(error);
            }

            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private static IQueryable<Booking> Filter(IQueryable<Booking> bookings, BookingQueryDto query)
        {
            if (query.From is DateTime from)
            {
                bookings = bookings.Where(b => b.CheckOutDate > from.Date);
            }

            if (query.To is DateTime to)
            {
                bookings = bookings.Where(b => b.CheckInDate <= to.Date);
            }

            if (query.Status is BookingStatus status)
            {
                bookings = bookings.Where(b => b.Status == status);
            }

            if (query.GuestId is int guestId)
            {
                bookings = bookings.Where(b => b.GuestId == guestId);
            }

            return bookings;
        }

        private static IQueryable<Booking> Sort(IQueryable<Booking> bookings, string sortBy, bool descending)
        {
            IOrderedQueryable<Booking> ordered;

            switch (sortBy.ToLowerInvariant())
            {
                case "checkin":
                    ordered = descending ? bookings.OrderByDescending(b => b.CheckInDate) : bookings.OrderBy(b => b.CheckInDate);
                    break;
                case "checkout":
                    ordered = descending ? bookings.OrderByDescending(b => b.CheckOutDate) : bookings.OrderBy(b => b.CheckOutDate);
                    break;
                case "price":
                    ordered = descending ? bookings.OrderByDescending(b => b.TotalPrice) : bookings.OrderBy(b => b.TotalPrice);
                    break;
                case "created":
                    ordered = descending ? bookings.OrderByDescending(b => b.CreatedAt) : bookings.OrderBy(b => b.CreatedAt);
                    break;
                default:
                    ordered = descending ? bookings.OrderByDescending(b => b.Id) : bookings.OrderBy(b => b.Id);
                    break;
            }

            return ordered.ThenBy(b => b.Id);
        }

        private static BookingDto ToDto(Booking booking)
        {
            return new BookingDto
            {
                Id = booking.Id,
                GuestId = booking.GuestId,
                RoomId = booking.RoomId,
                CheckInDate = booking.CheckInDate,
                CheckOutDate = booking.CheckOutDate,
                NumberOfGuests = booking.NumberOfGuests,
                Status = booking.Status,
                TotalPrice = booking.TotalPrice,
                CreatedAt = booking.CreatedAt
            };
        }

        private static void Apply(BookingSaveDto dto, Booking booking)
        {
            booking.GuestId = dto.GuestId;
            booking.RoomId = dto.RoomId;
            booking.CheckInDate = dto.CheckInDate!.Value.Date;
            booking.CheckOutDate = dto.CheckOutDate!.Value.Date;
            booking.NumberOfGuests = dto.NumberOfGuests;
        }

        private ObjectResult BookingNotFound(int id)
        {
            return Problem(detail: $"Booking with id {id} was not found.", statusCode: StatusCodes.Status404NotFound);
        }

        private ObjectResult ValidationProblemResult(ValidationError error)
        {
            return Problem(detail: error.Message, statusCode: error.StatusCode);
        }
    }
}