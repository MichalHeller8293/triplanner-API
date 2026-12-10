using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using TripPlanner.Api.Data;
using TripPlanner.Api.Dtos;
using TripPlanner.Api.Models;

//דוח - כמה אנשים נרשמו לכל יעד
namespace TripPlanner.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatsController : ControllerBase
    {
        // GET: api/stats/destinations
        [HttpGet("destinations")]
        [ProducesResponseType(StatusCodes.Status200OK)]

        public ActionResult<List<DestinationStatDto>> GetDestinations()
        {
            using var context = new DataContext();

            var stats = context.Bookings
            .AsNoTracking()
            //רק הזמנות פעילות נכללות בדוח
            .Where(b => b.Status == BookingStatus.Active)
            .GroupBy(b => b.Trip!.Destination)
            .Select(g => new DestinationStatDto
            {
                Destination = g.Key,
                BookingsCount = g.Count(),
                RegisteredPeople = g.Sum(b => b.People)
            })
            .OrderByDescending(s => s.BookingsCount)
            .ThenBy(s => s.Destination)
            .ToList();

            return Ok(stats);
        }
    }
}
