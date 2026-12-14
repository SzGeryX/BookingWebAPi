using System.Linq.Expressions;
using BookingWebAPi.Common;
using BookingWebAPi.Data;
using BookingWebAPi.DTOs;
using BookingWebAPi.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookingWebAPi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GuestsController : ControllerBase
    {
        private readonly BookingDbContext _context;

        public GuestsController(BookingDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public async Task<ActionResult<PagedResultDto<GuestDto>>> GetGuests([FromQuery] GuestQueryDto query)
        {
            IQueryable<Guest> guests = _context.Guests;

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                guests = guests.Where(g => g.Name.Contains(query.Search) || g.Email.Contains(query.Search));
            }

            var totalCount = await guests.CountAsync();

            var pageOfGuests = await Sort(guests, query.SortBy, query.Descending)
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            return new PagedResultDto<GuestDto>
            {
                Items = pageOfGuests.Select(ToDto).ToList(),
                TotalCount = totalCount,
                Page = query.Page,
                PageSize = query.PageSize
            };
        }


        [HttpGet("{id:int}")]
        public async Task<ActionResult<GuestDto>> GetGuest(int id)
        {
            var guest = await _context.Guests.FindAsync(id);

            if (guest == null)
            {
                throw new NotFoundException($"Guest with id {id} was not found.");
            }

            return ToDto(guest);
        }

        [HttpPost]
        public async Task<ActionResult<GuestDto>> CreateGuest(GuestSaveDto dto)
        {
            var email = dto.Email.Trim().ToLower();

            if (await _context.Guests.AnyAsync(g => g.Email == email))
            {
                throw new ConflictException($"A guest with the email '{email}' already exists.");
            }

            var guest = new Guest
            {
                Name = dto.Name.Trim(),
                Email = email,
                PhoneNumber = dto.PhoneNumber,
                RegisteredAt = DateTime.Now
            };

            _context.Guests.Add(guest);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetGuest), new { id = guest.Id }, ToDto(guest));
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateGuest(int id, GuestSaveDto dto)
        {
            var guest = await _context.Guests.FindAsync(id);

            if (guest == null)
            {
                throw new NotFoundException($"Guest with id {id} was not found.");
            }

            var email = dto.Email.Trim().ToLower();

            if (await _context.Guests.AnyAsync(g => g.Email == email && g.Id != id))
            {
                throw new ConflictException($"A guest with the email '{email}' already exists.");
            }

            guest.Name = dto.Name.Trim();
            guest.Email = email;
            guest.PhoneNumber = dto.PhoneNumber;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteGuest(int id)
        {
            var guest = await _context.Guests.FindAsync(id);

            if (guest == null)
            {
                throw new NotFoundException($"Guest with id {id} was not found.");
            }

            if (await _context.Bookings.AnyAsync(b => b.GuestId == id))
            {
                throw new ConflictException("This guest has bookings and cannot be deleted.");
            }

            _context.Guests.Remove(guest);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private static IQueryable<Guest> Sort(IQueryable<Guest> guests, string sortBy, bool descending)
        {
            Expression<Func<Guest, object>> key = sortBy.ToLowerInvariant() switch
            {
                "name" => g => g.Name,
                "email" => g => g.Email,
                "registered" => g => g.RegisteredAt,
                _ => g => g.Id
            };

            var ordered = descending ? guests.OrderByDescending(key) : guests.OrderBy(key);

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
    }
}