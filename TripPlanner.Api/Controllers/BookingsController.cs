using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripPlanner.Api.Data;
using TripPlanner.Api.Dtos;

namespace TripPlanner.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        // GET: api/bookings?userId=3
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult<List<BookingDto>> GetByUser([FromQuery] int userId)
        {
            using var context = new DataContext();

            var bookings = context.Bookings
                .AsNoTracking()
                .Include(b => b.Trip)
                .Where(b => b.UserId == userId)
                .ToList();

            var result = bookings.Select(b => new BookingDto
            {
                Id = b.Id,
                TripId = b.TripId,
                TripName = b.Trip!.Name,
                Destination = b.Trip.Destination,
                TripDate = b.Trip.Date,
                People = b.People,
                TotalPrice = b.TotalPrice,
                Status = b.Status.ToString(),
                CreatedAt = b.CreatedAt
            }).ToList();

            return Ok(result);
        }
    }
}