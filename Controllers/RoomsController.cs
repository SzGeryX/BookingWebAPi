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
    public class RoomsController : ControllerBase
    {
        private readonly BookingDbContext _context;

        public RoomsController(BookingDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public async Task<ActionResult<PagedResultDto<RoomDto>>> GetRooms([FromQuery] RoomQueryDto query)
        {
            IQueryable<Room> rooms = _context.Rooms.Include(r => r.RoomType);

            if (query.RoomTypeId.HasValue)
            {
                rooms = rooms.Where(r => r.RoomTypeId == query.RoomTypeId.Value);
            }

            if (query.Floor.HasValue)
            {
                rooms = rooms.Where(r => r.Floor == query.Floor.Value);
            }

            if (query.IsActive.HasValue)
            {
                rooms = rooms.Where(r => r.IsActive == query.IsActive.Value);
            }

            var totalCount = await rooms.CountAsync();

            var pageOfRooms = await Sort(rooms, query.SortBy, query.Descending)
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            return new PagedResultDto<RoomDto>
            {
                Items = pageOfRooms.Select(ToDto).ToList(),
                TotalCount = totalCount,
                Page = query.Page,
                PageSize = query.PageSize
            };
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<RoomDto>> GetRoom(int id)
        {
            var room = await _context.Rooms
                .Include(r => r.RoomType)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (room == null)
            {
                throw new NotFoundException($"Room with id {id} was not found.");
            }

            return ToDto(room);
        }


        [HttpPost]
        public async Task<ActionResult<RoomDto>> CreateRoom(RoomSaveDto dto)
        {
            if (!await _context.RoomTypes.AnyAsync(rt => rt.Id == dto.RoomTypeId))
            {
                throw new NotFoundException($"Room type with id {dto.RoomTypeId} was not found.");
            }

            if (await _context.Rooms.AnyAsync(r => r.Number == dto.Number))
            {
                throw new ConflictException($"A room with the number {dto.Number} already exists.");
            }

            var room = new Room
            {
                Number = dto.Number,
                Floor = dto.Floor,
                RoomTypeId = dto.RoomTypeId,
                IsActive = dto.IsActive
            };

            _context.Rooms.Add(room);
            await _context.SaveChangesAsync();

            var created = await _context.Rooms
                .Include(r => r.RoomType)
                .FirstAsync(r => r.Id == room.Id);

            return CreatedAtAction(nameof(GetRoom), new { id = room.Id }, ToDto(created));
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateRoom(int id, RoomSaveDto dto)
        {
            var room = await _context.Rooms.FindAsync(id);

            if (room == null)
            {
                throw new NotFoundException($"Room with id {id} was not found.");
            }

            if (!await _context.RoomTypes.AnyAsync(rt => rt.Id == dto.RoomTypeId))
            {
                throw new NotFoundException($"Room type with id {dto.RoomTypeId} was not found.");
            }

            if (await _context.Rooms.AnyAsync(r => r.Number == dto.Number && r.Id != id))
            {
                throw new ConflictException($"A room with the number {dto.Number} already exists.");
            }

            if (room.IsActive && !dto.IsActive)
            {
                var today = DateTime.Today;
                var hasOpenBookings = await _context.Bookings.AnyAsync(b =>
                    b.RoomId == id &&
                    b.Status != Model.BookingStatus.Cancelled &&
                    b.Status != Model.BookingStatus.CheckedOut &&
                    b.CheckOutDate > today);

                if (hasOpenBookings)
                {
                    throw new ConflictException("The room has upcoming or running bookings, so it cannot be deactivated.");
                }
            }

            room.Number = dto.Number;
            room.Floor = dto.Floor;
            room.RoomTypeId = dto.RoomTypeId;
            room.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteRoom(int id)
        {
            var room = await _context.Rooms.FindAsync(id);

            if (room == null)
            {
                throw new NotFoundException($"Room with id {id} was not found.");
            }

            if (await _context.Bookings.AnyAsync(b => b.RoomId == id))
            {
                throw new ConflictException("This room has bookings and cannot be deleted. Deactivate it instead.");
            }

            _context.Rooms.Remove(room);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private static IQueryable<Room> Sort(IQueryable<Room> rooms, string sortBy, bool descending)
        {
            Expression<Func<Room, object>> key = sortBy.ToLowerInvariant() switch
            {
                "number" => r => r.Number,
                "floor" => r => r.Floor,
                "price" => r => r.RoomType.PricePerNight,
                _ => r => r.Id
            };

            var ordered = descending ? rooms.OrderByDescending(key) : rooms.OrderBy(key);

            return ordered.ThenBy(r => r.Id);
        }

        private static RoomDto ToDto(Room room)
        {
            return new RoomDto
            {
                Id = room.Id,
                Number = room.Number,
                Floor = room.Floor,
                RoomTypeId = room.RoomTypeId,
                RoomTypeName = room.RoomType.Name,
                Capacity = room.RoomType.Capacity,
                PricePerNight = room.RoomType.PricePerNight,
                IsActive = room.IsActive
            };
        }
    }
}