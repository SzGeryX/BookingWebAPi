using BookingWebAPi.DTOs;
using BookingWebAPi.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookingWebAPi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly ReportService _reportService;

        public ReportsController(ReportService reportService)
        {
            _reportService = reportService;
        }

        [HttpGet("occupancy")]
        public async Task<ActionResult<List<RoomTypeOccupancyDto>>> GetOccupancy([FromQuery] PeriodQueryDto query)
        {
            return await _reportService.GetOccupancyAsync(query.From!.Value.Date, query.To!.Value.Date);
        }

        [HttpGet("revenue")]
        public async Task<ActionResult<List<MonthlyRevenueDto>>> GetRevenue([FromQuery] PeriodQueryDto query)
        {
            return await _reportService.GetRevenueAsync(query.From!.Value.Date, query.To!.Value.Date);
        }

        [HttpGet("room-ratings")]
        public async Task<ActionResult<List<RoomRatingDto>>> GetRoomRatings()
        {
            return await _reportService.GetRoomRatingsAsync();
        }

        [HttpGet("top-guests")]
        public async Task<ActionResult<List<TopGuestDto>>> GetTopGuests([FromQuery] TopGuestQueryDto query)
        {
            return await _reportService.GetTopGuestsAsync(query.Top);
        }
    }
}
