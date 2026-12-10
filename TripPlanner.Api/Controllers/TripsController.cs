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
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<TripPageDto> Get([FromQuery] TripQuery query)
        {
            if (query.MinPrice != null && query.MaxPrice != null && query.MinPrice > query.MaxPrice)
            {
                return BadRequest(new { message = "מחיר מינימום לא יכול להיות גדול ממחיר מקסימום" });
            }

            if (query.FromDate != null && query.ToDate != null && query.FromDate > query.ToDate)
            {
                return BadRequest(new { message = "תאריך התחלה לא יכול להיות אחרי תאריך סיום" });
            }

            int page = query.Page < 1 ? 1 : query.Page;
            int pageSize = query.PageSize < 1 ? 10 : query.PageSize;
            if (pageSize > 50)
            {
                pageSize = 50;
            }

            using var context = new DataContext();

            // 1. סינון: בונים את השאילתה בשלבים, עוד לא הולכים למסד
            IQueryable<Trip> trips = context.Trips.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(query.Destination))
            {
                string destination = query.Destination.Trim();
                trips = trips.Where(t => t.Destination.Contains(destination));
            }

            if (query.MinPrice != null)
            {
                trips = trips.Where(t => t.Price >= query.MinPrice.Value);
            }

            if (query.MaxPrice != null)
            {
                trips = trips.Where(t => t.Price <= query.MaxPrice.Value);
            }

            if (query.FromDate != null)
            {
                trips = trips.Where(t => t.Date >= query.FromDate.Value);
            }

            if (query.ToDate != null)
            {
                trips = trips.Where(t => t.Date <= query.ToDate.Value);
            }

            // 2. ספירה: אחרי הסינון, לפני העימוד
            int totalCount = trips.Count();

            // 3. מיון: תמיד יש מיון, גם כשלא ביקשו, כדי שהעמודים יהיו יציבים
            bool descending = query.SortDir.ToLower() == "desc";

            if (query.SortBy.ToLower() == "price")
            {
                trips = descending
                    ? trips.OrderByDescending(t => t.Price).ThenBy(t => t.Id)
                    : trips.OrderBy(t => t.Price).ThenBy(t => t.Id);
            }
            else
            {
                trips = descending
                    ? trips.OrderByDescending(t => t.Date).ThenBy(t => t.Id)
                    : trips.OrderBy(t => t.Date).ThenBy(t => t.Id);
            }

            // 4. עימוד, ורק עכשיו הולכים למסד
            var pageTrips = trips
                .Include(t => t.Tags)
                .Include(t => t.Bookings)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            int totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            return Ok(new TripPageDto
            {
                Items = pageTrips.Select(ToDto).ToList(),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize,
                TotalPages = totalPages
            });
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
                return NotFound(new { message = "הטיול לא נמצא" });
            }

            return Ok(ToDto(trip));
        }

        // GET: api/trips/available
        [HttpGet("available")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult<List<TripDto>> GetAvailable()
        {
            using var context = new DataContext();

            var now = DateTime.Now;

            var trips = context.Trips
                .AsNoTracking()
                .Where(t => t.Date > now)
                .Where(t => t.MaxPeople - t.Bookings
                    .Where(b => b.Status == BookingStatus.Active)
                    .Sum(b => b.People) > 0)
                .Include(t => t.Tags)
                .Include(t => t.Bookings)
                .OrderBy(t => t.Date)
                .ThenBy(t => t.Id)
                .ToList();

            return Ok(trips.Select(ToDto).ToList());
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

            //טרנזקציה: אם משהו משתבש, לא נשמור את הטיול במסד
            using var transaction = context.Database.BeginTransaction();
            try
            {
                context.Trips.Add(trip);
                context.SaveChanges();
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }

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
