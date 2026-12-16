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
    public class RoomsController : ControllerBase
    {
        private const int SqliteUniqueConstraintError = 2067;

        private readonly BookingDbContext _context;
        private readonly RoomService _roomService;

        public RoomsController(BookingDbContext context, RoomService roomService)
        {
            _context = context;
            _roomService = roomService;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResultDto<RoomDto>>> GetRooms([FromQuery] RoomQueryDto query)
        {
            var rooms = Filter(_context.Rooms, query);
            var totalCount = await rooms.CountAsync();

            var items = await Sort(rooms, query.SortBy, query.Descending)
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .Include(r => r.RoomType)
                .Select(r => ToDto(r))
                .ToListAsync();

            return new PagedResultDto<RoomDto>
            {
                Items = items,
                TotalCount = totalCount,
                Page = query.Page,
                PageSize = query.PageSize
            };
        }

        [HttpGet("available")]
        public async Task<ActionResult<PagedResultDto<RoomDto>>> GetAvailableRooms([FromQuery] AvailableRoomQueryDto query)
        {
            var checkIn = query.CheckInDate!.Value.Date;
            var checkOut = query.CheckOutDate!.Value.Date;

            var rooms = _context.Rooms
                .Where(r => r.IsActive)
                .Where(r => r.RoomType.Capacity >= query.Guests)
                .Where(r => !r.Bookings.Any(b =>
                    b.Status != BookingStatus.Cancelled &&
                    b.CheckInDate < checkOut &&
                    b.CheckOutDate > checkIn));

            var totalCount = await rooms.CountAsync();

            var items = await Sort(rooms, query.SortBy, query.Descending)
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .Include(r => r.RoomType)
                .Select(r => ToDto(r))
                .ToListAsync();

            return new PagedResultDto<RoomDto>
            {
                Items = items,
                TotalCount = totalCount,
                Page = query.Page,
                PageSize = query.PageSize
            };
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<RoomDto>> GetRoom(int id)
        {
            var room = await _context.Rooms
                .Where(r => r.Id == id)
                .Include(r => r.RoomType)
                .Select(r => ToDto(r))
                .FirstOrDefaultAsync();

            if (room == null)
            {
                return RoomNotFound(id);
            }

            return room;
        }

        [HttpPost]
        public async Task<ActionResult<RoomDto>> CreateRoom(RoomSaveDto dto)
        {
            var error = await _roomService.ValidateRoomAsync(dto);

            if (error != null)
            {
                return ValidationProblemResult(error);
            }

            var room = new Room();
            Apply(dto, room);

            _context.Rooms.Add(room);

            if (!await TrySaveAsync())
            {
                return ValidationProblemResult(_roomService.NumberConflict(room.Number));
            }

            await _context.Entry(room).Reference(r => r.RoomType).LoadAsync();

            return CreatedAtAction(nameof(GetRoom), new { id = room.Id }, ToDto(room));
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateRoom(int id, RoomSaveDto dto)
        {
            var room = await _context.Rooms.FindAsync(id);

            if (room == null)
            {
                return RoomNotFound(id);
            }

            var error = await _roomService.ValidateRoomAsync(dto, id)
                ?? await _roomService.ValidateDeactivationAsync(room, dto);

            if (error != null)
            {
                return ValidationProblemResult(error);
            }

            Apply(dto, room);

            if (!await TrySaveAsync())
            {
                return ValidationProblemResult(_roomService.NumberConflict(room.Number));
            }

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteRoom(int id)
        {
            var room = await _context.Rooms.FindAsync(id);

            if (room == null)
            {
                return RoomNotFound(id);
            }

            var error = await _roomService.ValidateDeleteAsync(id);

            if (error != null)
            {
                return ValidationProblemResult(error);
            }

            _context.Rooms.Remove(room);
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

        private static IQueryable<Room> Filter(IQueryable<Room> rooms, RoomQueryDto query)
        {
            if (query.RoomTypeId is int roomTypeId)
            {
                rooms = rooms.Where(r => r.RoomTypeId == roomTypeId);
            }

            if (query.Floor is int floor)
            {
                rooms = rooms.Where(r => r.Floor == floor);
            }

            if (query.IsActive is bool isActive)
            {
                rooms = rooms.Where(r => r.IsActive == isActive);
            }

            return rooms;
        }

        private static IQueryable<Room> Sort(IQueryable<Room> rooms, string sortBy, bool descending)
        {
            IOrderedQueryable<Room> ordered;

            switch (sortBy.ToLowerInvariant())
            {
                case "number":
                    ordered = descending ? rooms.OrderByDescending(r => r.Number) : rooms.OrderBy(r => r.Number);
                    break;
                case "floor":
                    ordered = descending ? rooms.OrderByDescending(r => r.Floor) : rooms.OrderBy(r => r.Floor);
                    break;
                case "capacity":
                    ordered = descending ? rooms.OrderByDescending(r => r.RoomType.Capacity) : rooms.OrderBy(r => r.RoomType.Capacity);
                    break;
                case "price":
                    ordered = descending ? rooms.OrderByDescending(r => r.RoomType.PricePerNight) : rooms.OrderBy(r => r.RoomType.PricePerNight);
                    break;
                default:
                    ordered = descending ? rooms.OrderByDescending(r => r.Id) : rooms.OrderBy(r => r.Id);
                    break;
            }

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

        private static void Apply(RoomSaveDto dto, Room room)
        {
            room.Number = dto.Number;
            room.Floor = dto.Floor;
            room.RoomTypeId = dto.RoomTypeId;
            room.IsActive = dto.IsActive;
        }

        private ObjectResult RoomNotFound(int id)
        {
            return Problem(detail: $"Room with id {id} was not found.", statusCode: StatusCodes.Status404NotFound);
        }

        private ObjectResult ValidationProblemResult(ValidationError error)
        {
            return Problem(detail: error.Message, statusCode: error.StatusCode);
        }
    }
}
