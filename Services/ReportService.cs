using BookingWebAPi.Data;
using BookingWebAPi.DTOs;
using BookingWebAPi.Model;
using Microsoft.EntityFrameworkCore;

namespace BookingWebAPi.Services
{
    public class ReportService
    {
        private readonly BookingDbContext _context;

        public ReportService(BookingDbContext context)
        {
            _context = context;
        }

        public async Task<List<RoomTypeOccupancyDto>> GetOccupancyAsync(DateTime from, DateTime to)
        {
            var daysInPeriod = (to - from).Days;
            var cancelled = BookingStatus.Cancelled.ToText();

            var bookingStats = await _context.Database.SqlQuery<RoomTypeBookingStats>($@"
                SELECT r.RoomTypeId AS RoomTypeId,
                       COUNT(*) AS BookingCount,
                       SUM(julianday(MIN(b.CheckOutDate, {to})) - julianday(MAX(b.CheckInDate, {from}))) AS BookedNights
                FROM Bookings b
                JOIN Rooms r ON r.Id = b.RoomId
                WHERE b.Status <> {cancelled}
                  AND b.CheckInDate < {to}
                  AND b.CheckOutDate > {from}
                GROUP BY r.RoomTypeId").ToListAsync();

            var roomTypes = await _context.RoomTypes
                .OrderBy(rt => rt.Id)
                .Select(rt => new
                {
                    rt.Id,
                    rt.Name,
                    ActiveRoomCount = rt.Rooms.Count(r => r.IsActive)
                })
                .ToListAsync();

            var result = new List<RoomTypeOccupancyDto>();

            foreach (var roomType in roomTypes)
            {
                var stats = bookingStats.FirstOrDefault(s => s.RoomTypeId == roomType.Id);
                var bookedNights = stats?.BookedNights ?? 0;
                var availableNights = roomType.ActiveRoomCount * daysInPeriod;

                result.Add(new RoomTypeOccupancyDto
                {
                    RoomTypeId = roomType.Id,
                    RoomTypeName = roomType.Name,
                    ActiveRoomCount = roomType.ActiveRoomCount,
                    BookingCount = stats?.BookingCount ?? 0,
                    BookedNights = bookedNights,
                    OccupancyPercent = availableNights == 0 ? 0 : Math.Round(bookedNights / availableNights * 100, 1)
                });
            }

            return result;
        }

        public async Task<List<MonthlyRevenueDto>> GetRevenueAsync(DateTime from, DateTime to)
        {
            return await _context.Bookings
                .Where(b => b.Status != BookingStatus.Cancelled)
                .Where(b => b.CheckInDate >= from && b.CheckInDate < to)
                .GroupBy(b => new { b.CheckInDate.Year, b.CheckInDate.Month })
                .OrderBy(g => g.Key.Year)
                .ThenBy(g => g.Key.Month)
                .Select(g => new MonthlyRevenueDto
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    BookingCount = g.Count(),
                    Revenue = g.Sum(b => b.TotalPrice)
                })
                .ToListAsync();
        }

        public async Task<List<RoomRatingDto>> GetRoomRatingsAsync()
        {
            return await _context.Reviews
                .GroupBy(r => new { r.Booking.RoomId, r.Booking.Room.Number })
                .Select(g => new RoomRatingDto
                {
                    RoomId = g.Key.RoomId,
                    RoomNumber = g.Key.Number,
                    ReviewCount = g.Count(),
                    AverageRating = Math.Round(g.Average(r => r.Rating), 2)
                })
                .OrderByDescending(r => r.AverageRating)
                .ThenBy(r => r.RoomNumber)
                .ToListAsync();
        }

        public async Task<List<TopGuestDto>> GetTopGuestsAsync(int top)
        {
            return await _context.Bookings
                .Where(b => b.Status != BookingStatus.Cancelled)
                .GroupBy(b => new { b.GuestId, b.Guest.Name })
                .Select(g => new TopGuestDto
                {
                    GuestId = g.Key.GuestId,
                    GuestName = g.Key.Name,
                    BookingCount = g.Count(),
                    TotalSpent = g.Sum(b => b.TotalPrice)
                })
                .OrderByDescending(g => g.BookingCount)
                .ThenByDescending(g => g.TotalSpent)
                .Take(top)
                .ToListAsync();
        }
    }
}
