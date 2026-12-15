using BookingWebAPi.Data;
using BookingWebAPi.DTOs;
using BookingWebAPi.Model;
using BookingWebAPi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace BookingWebAPi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GuestsController : ControllerBase
    {
        private const int SqliteUniqueConstraintError = 2067;

        private readonly BookingDbContext _context;
        private readonly GuestService _guestService;

        public GuestsController(BookingDbContext context, GuestService guestService)
        {
            _context = context;
            _guestService = guestService;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResultDto<GuestDto>>> GetGuests([FromQuery] GuestQueryDto query)
        {
            var guests = Filter(_context.Guests, query);
            var totalCount = await guests.CountAsync();

            var items = await Sort(guests, query.SortBy, query.Descending)
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(g => ToDto(g))
                .ToListAsync();

            return new PagedResultDto<GuestDto>
            {
                Items = items,
                TotalCount = totalCount,
                Page = query.Page,
                PageSize = query.PageSize
            };
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<GuestDto>> GetGuest(int id)
        {
            var guest = await _context.Guests
                .Where(g => g.Id == id)
                .Select(g => ToDto(g))
                .FirstOrDefaultAsync();

            if (guest == null)
            {
                return GuestNotFound(id);
            }

            return guest;
        }

        [HttpPost]
        public async Task<ActionResult<GuestDto>> CreateGuest(GuestSaveDto dto)
        {
            var error = await _guestService.ValidateGuestAsync(dto);

            if (error != null)
            {
                return ValidationProblemResult(error);
            }

            var guest = new Guest { RegisteredAt = DateTime.Now };
            Apply(dto, guest);

            _context.Guests.Add(guest);

            if (!await TrySaveAsync())
            {
                return ValidationProblemResult(_guestService.EmailConflict(guest.Email));
            }

            return CreatedAtAction(nameof(GetGuest), new { id = guest.Id }, ToDto(guest));
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateGuest(int id, GuestSaveDto dto)
        {
            var guest = await _context.Guests.FindAsync(id);

            if (guest == null)
            {
                return GuestNotFound(id);
            }

            var error = await _guestService.ValidateGuestAsync(dto, id);

            if (error != null)
            {
                return ValidationProblemResult(error);
            }

            Apply(dto, guest);

            if (!await TrySaveAsync())
            {
                return ValidationProblemResult(_guestService.EmailConflict(guest.Email));
            }

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteGuest(int id)
        {
            var guest = await _context.Guests.FindAsync(id);

            if (guest == null)
            {
                return GuestNotFound(id);
            }

            var error = await _guestService.ValidateDeleteAsync(id);

            if (error != null)
            {
                return ValidationProblemResult(error);
            }

            _context.Guests.Remove(guest);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private async Task<bool> TrySaveAsync()
        {
            try
            {
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqliteException { SqliteExtendedErrorCode: SqliteUniqueConstraintError })
            {
                return false;
            }
        }

        private static IQueryable<Guest> Filter(IQueryable<Guest> guests, GuestQueryDto query)
        {
            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                guests = guests.Where(g => g.Name.Contains(query.Search) || g.Email.Contains(query.Search));
            }

            return guests;
        }

        private static IQueryable<Guest> Sort(IQueryable<Guest> guests, string sortBy, bool descending)
        {
            IOrderedQueryable<Guest> ordered;

            switch (sortBy.ToLowerInvariant())
            {
                case "name":
                    ordered = descending ? guests.OrderByDescending(g => g.Name) : guests.OrderBy(g => g.Name);
                    break;
                case "email":
                    ordered = descending ? guests.OrderByDescending(g => g.Email) : guests.OrderBy(g => g.Email);
                    break;
                case "registered":
                    ordered = descending ? guests.OrderByDescending(g => g.RegisteredAt) : guests.OrderBy(g => g.RegisteredAt);
                    break;
                default:
                    ordered = descending ? guests.OrderByDescending(g => g.Id) : guests.OrderBy(g => g.Id);
                    break;
            }

            return ordered.ThenBy(g => g.Id);
        }

        private static GuestDto ToDto(Guest guest)
        {
            return new GuestDto
            {
                Id = guest.Id,
                Name = guest.Name,
                Email = guest.Email,
                PhoneNumber = guest.PhoneNumber,
                RegisteredAt = guest.RegisteredAt
            };
        }

        private static void Apply(GuestSaveDto dto, Guest guest)
        {
            guest.Name = dto.Name.Trim();
            guest.Email = dto.Email.Trim().ToLower();
            guest.PhoneNumber = dto.PhoneNumber;
        }

        private ObjectResult GuestNotFound(int id)
        {
            return Problem(detail: $"Guest with id {id} was not found.", statusCode: StatusCodes.Status404NotFound);
        }

        private ObjectResult ValidationProblemResult(ValidationError error)
        {
            return Problem(detail: error.Message, statusCode: error.StatusCode);
        }
    }
}
