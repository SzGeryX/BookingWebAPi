using System.Linq.Expressions;
using BookingWebAPi.Data;
using BookingWebAPi.DTOs;
using BookingWebAPi.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace BookingWebAPi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomTypesController : ControllerBase
    {
        private const int SqliteUniqueConstraintError = 2067;

        private readonly BookingDbContext _context;

        public RoomTypesController(BookingDbContext context)
        {
            _context = context;
        }

        // GET: api/RoomTypes
        [HttpGet]
        public async Task<ActionResult<PagedResultDto<RoomTypeDto>>> GetRoomTypes([FromQuery] RoomTypeQueryDto query)
        {
            var roomTypes = _context.RoomTypes;
            var totalCount = await roomTypes.CountAsync();

            var items = await Sort(roomTypes, query.SortBy, query.Descending)
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(r => ToDto(r))
                .ToListAsync();

            return new PagedResultDto<RoomTypeDto>
            {
                Items = items,
                TotalCount = totalCount,
                Page = query.Page,
                PageSize = query.PageSize
            };
        }

        // GET: api/RoomTypes/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<RoomTypeDto>> GetRoomType(int id)
        {
            var roomType = await _context.RoomTypes
                .Where(r => r.Id == id)
                .Select(r => ToDto(r))
                .FirstOrDefaultAsync();

            if (roomType == null)
            {
                return RoomTypeNotFound(id);
            }

            return roomType;
        }

        // POST: api/RoomTypes
        [HttpPost]
        public async Task<ActionResult<RoomTypeDto>> CreateRoomType(RoomTypeSaveDto dto)
        {
            var roomType = new RoomType();
            Apply(dto, roomType);

            if (await NameExistsAsync(roomType.Name))
            {
                return NameConflict(roomType.Name);
            }

            _context.RoomTypes.Add(roomType);

            if (!await TrySaveAsync())
            {
                return NameConflict(roomType.Name);
            }

            return CreatedAtAction(nameof(GetRoomType), new { id = roomType.Id }, ToDto(roomType));
        }

        // PUT: api/RoomTypes/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateRoomType(int id, RoomTypeSaveDto dto)
        {
            var roomType = await _context.RoomTypes.FindAsync(id);

            if (roomType == null)
            {
                return RoomTypeNotFound(id);
            }

            Apply(dto, roomType);

            if (await NameExistsAsync(roomType.Name, id))
            {
                return NameConflict(roomType.Name);
            }

            if (!await TrySaveAsync())
            {
                return NameConflict(roomType.Name);
            }

            return NoContent();
        }

        // DELETE: api/RoomTypes/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteRoomType(int id)
        {
            var roomType = await _context.RoomTypes.FindAsync(id);

            if (roomType == null)
            {
                return RoomTypeNotFound(id);
            }

            if (await _context.RoomTypes.AnyAsync(r => r.Id == id && r.Rooms.Any()))
            {
                return Problem(
                    detail: "This room type still has rooms and cannot be deleted.",
                    statusCode: StatusCodes.Status409Conflict);
            }

            _context.RoomTypes.Remove(roomType);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private static IQueryable<RoomType> Sort(IQueryable<RoomType> roomTypes, string sortBy, bool descending)
        {
            Expression<Func<RoomType, object>> key = sortBy.ToLowerInvariant() switch
            {
                "name" => r => r.Name,
                "capacity" => r => r.Capacity,
                "price" => r => r.PricePerNight,
                _ => r => r.Id
            };

            var ordered = descending ? roomTypes.OrderByDescending(key) : roomTypes.OrderBy(key);

            return ordered.ThenBy(r => r.Id);
        }

        private static RoomTypeDto ToDto(RoomType roomType)
        {
            return new RoomTypeDto
            {
                Id = roomType.Id,
                Name = roomType.Name,
                Capacity = roomType.Capacity,
                PricePerNight = roomType.PricePerNight,
                Description = roomType.Description
            };
        }

        private static void Apply(RoomTypeSaveDto dto, RoomType roomType)
        {
            roomType.Name = dto.Name.Trim();
            roomType.Capacity = dto.Capacity;
            roomType.PricePerNight = dto.PricePerNight;
            roomType.Description = dto.Description;
        }

        private Task<bool> NameExistsAsync(string name, int? excludedId = null)
        {
            return _context.RoomTypes.AnyAsync(r => r.Name == name && r.Id != excludedId);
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

        private ObjectResult RoomTypeNotFound(int id)
        {
            return Problem(detail: $"Room type with id {id} was not found.", statusCode: StatusCodes.Status404NotFound);
        }

        private ObjectResult NameConflict(string name)
        {
            return Problem(detail: $"A room type named '{name}' already exists.", statusCode: StatusCodes.Status409Conflict);
        }
    }
}