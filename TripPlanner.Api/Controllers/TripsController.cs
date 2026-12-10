using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripPlanner.Api.Data;
using TripPlanner.Api.Dtos;
using TripPlanner.Api.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace TripPlanner.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TripsController : ControllerBase
    {
        // GET: api/<TripsController>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult<List<TripDto>> Get()
        {
            using var context = new DataContext();

            var trips = context.Trips
                .AsNoTracking()
                .Include(t => t.Tags)
                .Include(t => t.Bookings)
                .OrderBy(t => t.Date)
                .ToList();

            return Ok(trips.Select(ToDto).ToList());
        }

        // GET api/<TripsController>/5
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public ActionResult<TripDto> Get(int id)
        {
            using var context = new DataContext();

            var trip = context.Trips
                .AsNoTracking()
                .Include(t => t.Tags)
                .Include(t => t.Bookings)
                .FirstOrDefault(t => t.Id == id);
            
            if (trip == null)
            {
                return NotFound(new { message = "הטיול לא נמצאה" });
            }

            return Ok(ToDto(trip));
        }

        // POST api/<TripsController>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<TripDto> Post([FromBody] TripCreateDto dto)
        {
            using var context = new DataContext();
            

            var tagIds = dto.TagIds.Distinct().ToList();
            var tags = context.Tags.Where(t => tagIds.Contains(t.Id)).ToList();

            if(tags.Count != tagIds.Count)
            {
                return BadRequest(new { message = "אחת התגיות שנבחרו לא קיימת" });
            }

            var trip = new Trip
            {
                Name = dto.Name.Trim(),
                Destination = dto.Destination.Trim(),
                Date = dto.Date,
                DurationDays = dto.DurationDays,
                Price = dto.Price,
                MaxPeople = dto.MaxPeople,
                Description = dto.Description,
                ImageUrl = dto.ImageUrl,
                Tags = tags
            };

            context.Trips.Add(trip);
            context.SaveChanges();

            return StatusCode(201, ToDto(trip));
        }

        // PUT api/<TripsController>/5
        // PUT: api/trips/5
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public ActionResult<TripDto> Put(int id, [FromBody] TripUpdateDto dto)
        {
            using var context = new DataContext();

            var trip = context.Trips
                .Include(t => t.Tags)
                .Include(t => t.Bookings)
                .FirstOrDefault(t => t.Id == id);

            if (trip == null)
            {
                return NotFound(new { message = "הטיול לא נמצא" });
            }

            if (trip.Bookings.Any(b => b.Status == BookingStatus.Active))
            {
                return Conflict(new { message = "אי אפשר לעדכן טיול שיש בו הרשמות" });
            }

            var tagIds = dto.TagIds.Distinct().ToList();
            var tags = context.Tags.Where(t => tagIds.Contains(t.Id)).ToList();

            if (tags.Count != tagIds.Count)
            {
                return BadRequest(new { message = "אחת התגיות שנבחרו לא קיימת" });
            }

            trip.Name = dto.Name.Trim();
            trip.Destination = dto.Destination.Trim();
            trip.Date = dto.Date;
            trip.DurationDays = dto.DurationDays;
            trip.Price = dto.Price;
            trip.MaxPeople = dto.MaxPeople;
            trip.Description = dto.Description;
            trip.ImageUrl = dto.ImageUrl;

            trip.Tags.Clear();
            foreach (var tag in tags)
            {
                trip.Tags.Add(tag);
            }

            context.SaveChanges();

            return Ok(ToDto(trip));
        }

        // DELETE api/<TripsController>/5
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public IActionResult Delete(int id)
        {
            using var context = new DataContext();

            var trip = context.Trips
                .Include(t => t.Bookings)
                .FirstOrDefault(t => t.Id == id);

            if (trip == null)
            {
                return NotFound(new { message = "הטיול לא נמצא" });
            }

            if (trip.Bookings.Any())
            {
                return Conflict(new { message = "אי אפשר למחוק טיול שיש בו הזמנות" });
            }

            context.Trips.Remove(trip);
            context.SaveChanges();

            return NoContent();
        }

        // המרה מטיול ל-DTO. משמשת את כל הפעולות, כדי לא לכתוב את אותו קוד פעמיים
        private static TripDto ToDto(Trip trip)
        {
            int registeredCount = trip.Bookings
                .Where(b => b.Status == BookingStatus.Active)
                .Sum(b => b.People);

            return new TripDto
            {
                Id = trip.Id,
                Name = trip.Name,
                Destination = trip.Destination,
                Date = trip.Date,
                DurationDays = trip.DurationDays,
                EndDate = trip.EndDate,
                Price = trip.Price,
                MaxPeople = trip.MaxPeople,
                Description = trip.Description,
                ImageUrl = trip.ImageUrl,
                Tags = trip.Tags.Select(t => t.Name).ToList(),
                RegisteredCount = registeredCount,
                AvailableSeats = trip.MaxPeople - registeredCount,
                IsPast = trip.IsPast
            };
        }
    }

}
