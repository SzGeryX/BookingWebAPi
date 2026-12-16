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
    public class ReviewsController : ControllerBase
    {
        private readonly BookingDbContext _context;
        private readonly ReviewService _reviewService;

        public ReviewsController(BookingDbContext context, ReviewService reviewService)
        {
            _context = context;
            _reviewService = reviewService;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResultDto<ReviewDto>>> GetReviews([FromQuery] ReviewQueryDto query)
        {
            var reviews = Filter(_context.Reviews, query);
            var totalCount = await reviews.CountAsync();

            var items = await Sort(reviews, query.SortBy, query.Descending)
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(r => ToDto(r))
                .ToListAsync();

            return new PagedResultDto<ReviewDto>
            {
                Items = items,
                TotalCount = totalCount,
                Page = query.Page,
                PageSize = query.PageSize
            };
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ReviewDto>> GetReview(int id)
        {
            var review = await _context.Reviews
                .Where(r => r.Id == id)
                .Select(r => ToDto(r))
                .FirstOrDefaultAsync();

            if (review == null)
            {
                return Problem(detail: $"Review with id {id} was not found.", statusCode: StatusCodes.Status404NotFound);
            }

            return review;
        }

        [HttpPost]
        public async Task<ActionResult<ReviewDto>> CreateReview(ReviewSaveDto dto)
        {
            var error = await _reviewService.ValidateReviewAsync(dto);

            if (error != null)
            {
                return Problem(detail: error.Message, statusCode: error.StatusCode);
            }

            var review = new Review
            {
                BookingId = dto.BookingId,
                Rating = dto.Rating,
                Comment = dto.Comment,
                CreatedAt = DateTime.Now
            };

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetReview), new { id = review.Id }, ToDto(review));
        }

        private static IQueryable<Review> Filter(IQueryable<Review> reviews, ReviewQueryDto query)
        {
            if (query.RoomId is int roomId)
            {
                reviews = reviews.Where(r => r.Booking.RoomId == roomId);
            }

            if (query.MinRating is int minRating)
            {
                reviews = reviews.Where(r => r.Rating >= minRating);
            }

            return reviews;
        }

        private static IQueryable<Review> Sort(IQueryable<Review> reviews, string sortBy, bool descending)
        {
            IOrderedQueryable<Review> ordered;

            switch (sortBy.ToLowerInvariant())
            {
                case "rating":
                    ordered = descending ? reviews.OrderByDescending(r => r.Rating) : reviews.OrderBy(r => r.Rating);
                    break;
                case "created":
                    ordered = descending ? reviews.OrderByDescending(r => r.CreatedAt) : reviews.OrderBy(r => r.CreatedAt);
                    break;
                default:
                    ordered = descending ? reviews.OrderByDescending(r => r.Id) : reviews.OrderBy(r => r.Id);
                    break;
            }

            return ordered.ThenBy(r => r.Id);
        }

        private static ReviewDto ToDto(Review review)
        {
            return new ReviewDto
            {
                Id = review.Id,
                BookingId = review.BookingId,
                Rating = review.Rating,
                Comment = review.Comment,
                CreatedAt = review.CreatedAt
            };
        }
    }
}
