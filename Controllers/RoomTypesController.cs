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
    public class RoomTypesController : ControllerBase
    {
        private const int SqliteUniqueConstraintError = 2067;

        private readonly BookingDbContext _context;
        private readonly RoomTypeService _roomTypeService;

        public RoomTypesController(BookingDbContext context, RoomTypeService roomTypeService)
        {
            _context = context;
            _roomTypeService = roomTypeService;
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
            var error = await _roomTypeService.ValidateRoomTypeAsync(dto);

            if (error != null)
            {
                return ValidationProblemResult(error);
            }

            var roomType = new RoomType();
            Apply(dto, roomType);

            _context.RoomTypes.Add(roomType);

            if (!await TrySaveAsync())
            {
                return ValidationProblemResult(_roomTypeService.NameConflict(roomType.Name));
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

            var error = await _roomTypeService.ValidateRoomTypeAsync(dto, id);

            if (error != null)
            {
                return ValidationProblemResult(error);
            }

            Apply(dto, roomType);

            if (!await TrySaveAsync())
            {
                return ValidationProblemResult(_roomTypeService.NameConflict(roomType.Name));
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

            var error = await _roomTypeService.ValidateDeleteAsync(id);

            if (error != null)
            {
                return ValidationProblemResult(error);
            }

            _context.RoomTypes.Remove(roomType);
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

        private static IQueryable<RoomType> Sort(IQueryable<RoomType> roomTypes, string sortBy, bool descending)
        {
            IOrderedQueryable<RoomType> ordered;

            switch (sortBy.ToLowerInvariant())
            {
                case "name":
                    ordered = descending ? roomTypes.OrderByDescending(r => r.Name) : roomTypes.OrderBy(r => r.Name);
                    break;
                case "capacity":
                    ordered = descending ? roomTypes.OrderByDescending(r => r.Capacity) : roomTypes.OrderBy(r => r.Capacity);
                    break;
                case "price":
                    ordered = descending ? roomTypes.OrderByDescending(r => r.PricePerNight) : roomTypes.OrderBy(r => r.PricePerNight);
                    break;
                default:
                    ordered = descending ? roomTypes.OrderByDescending(r => r.Id) : roomTypes.OrderBy(r => r.Id);
                    break;
            }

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

        private ObjectResult RoomTypeNotFound(int id)
        {
            return Problem(detail: $"Room type with id {id} was not found.", statusCode: StatusCodes.Status404NotFound);
        }

        private ObjectResult ValidationProblemResult(ValidationError error)
        {
            return Problem(detail: error.Message, statusCode: error.StatusCode);
        }
    }
}