using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using TripPlanner.Api.Data;
using TripPlanner.Api.Dtos;
using TripPlanner.Api.Models;

namespace TripPlanner.Api.Controllers
{
    // בקר הדוחות הסטטיסטיים של המערכת
    [Route("api/[controller]")]
    [ApiController]
    public class StatsController : ControllerBase
    {
        // GET: api/stats/destinations - מספר ההזמנות והנרשמים לפי יעד
        [HttpGet("destinations")]
        [ProducesResponseType(StatusCodes.Status200OK)]

        public ActionResult<List<DestinationStatDto>> GetDestinations()
        {
            // פותחים חיבור למסד ומפיקים את הדוח רק מהזמנות פעילות
            using var context = new DataContext();

            var stats = context.Bookings
            .AsNoTracking()
            // רק הזמנות פעילות נכללות בדוח
            .Where(b => b.Status == BookingStatus.Active)
            .GroupBy(b => b.Trip!.Destination)
            .Select(g => new DestinationStatDto
            {
                Destination = g.Key,
                BookingsCount = g.Count(),
                RegisteredPeople = g.Sum(b => b.People)
            })
.OrderByDescending(s => s.RegisteredPeople)
.ThenBy(s => s.Destination)
            .ToList();

            return Ok(stats);
        }

        // GET: api/stats/top-trips?n=5 - הטיולים עם מספר הנרשמים הגבוה ביותר
        [HttpGet("top-trips")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult<List<TopTripDto>> GetTopTrips([FromQuery] int n = 5)
        {
            // מגבילים את מספר התוצאות כדי למנוע בקשה גדולה מדי
            if (n < 1)
            {
                n = 5;
            }
            if (n > 20)
            {
                n = 20;
            }

            using var context = new DataContext();

            // מחשבים את מספר הנרשמים רק מהזמנות פעילות ומחזירים את הטיולים המובילים
            var top = context.Trips
                .AsNoTracking()
                .Select(t => new TopTripDto
                {
                    TripId = t.Id,
                    Name = t.Name,
                    Destination = t.Destination,
                    RegisteredPeople = t.Bookings
                        .Where(b => b.Status == BookingStatus.Active)
                        .Sum(b => b.People)
                })
                .Where(x => x.RegisteredPeople > 0)
                .OrderByDescending(x => x.RegisteredPeople)
                .ThenBy(x => x.TripId)
                .Take(n)
                .ToList();

            return Ok(top);
        }

        // GET: api/stats/revenue - הכנסות ברוטו ונטו לכל טיול
        [HttpGet("revenue")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult<List<TripRevenueDto>> GetRevenue()
        {
            using var context = new DataContext();

            // ההכנסות מחושבות רק מהזמנות פעילות; לקבוצה של 5 אנשים ומעלה ניתנת הנחה
            var revenue = context.Bookings
       .AsNoTracking()
       .Where(b => b.Status == BookingStatus.Active)
       .GroupBy(b => new { b.TripId, b.Trip!.Name, b.Trip.Destination })
       .Select(g => new TripRevenueDto
       {
           TripId = g.Key.TripId,
           Name = g.Key.Name,
           Destination = g.Key.Destination,
           RegisteredPeople = g.Sum(b => b.People),
           Revenue = g.Sum(b => b.People * b.Trip!.Price),
           NetRevenue = g.Sum
           (b => b.People >= 5
           ? b.People * b.Trip!.Price * 0.9m
           : b.People * b.Trip!.Price)
       })
       .OrderByDescending(r => r.Revenue)
       .ThenBy(r => r.TripId)
       .ToList();

            return Ok(revenue);

        }

    }
}
