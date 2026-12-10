using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripPlanner.Api.Data;
using TripPlanner.Api.Dtos;
using TripPlanner.Api.Models;

namespace TripPlanner.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        //אפשר לבטל הזמנה רק עד 3 ימים לפני הטיול
        private const int CancellationDaysBeforeTrip = 3;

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

            var result = bookings.Select(b => ToDto(b)).ToList();

            return Ok(result);
        }

        // POST: api/bookings
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public ActionResult<BookingDto> Create([FromBody] BookingCreateDto dto)
        {
            using var context = new DataContext();

            bool userExists = context.Users.Any(u => u.Id == dto.UserId);
            if (!userExists)
            {
                return NotFound(new { message = "המשתמש לא נמצא" });
            }

            var trip = context.Trips.FirstOrDefault(t => t.Id == dto.TripId);
            if (trip == null)
            {
                return NotFound(new { message = "הטיול לא נמצא" });
            }

            //חוק שאי אפשר להרשם פעמיים לאותו טיול
            bool alreadyBooked = context.Bookings.Any(b =>
                b.UserId == dto.UserId &&
                b.TripId == dto.TripId &&
                b.Status == BookingStatus.Active);
            if (alreadyBooked)
            {
                // 409 = התנגשות: יש כבר הזמנה פעילה כזו
                return Conflict(new { message = "את כבר רשומה לטיול הזה" });
            }

            //אי אפשר להרשם לטיול שכבר עבר
            if (trip.IsPast)
            {
                return Conflict(new { message = "אי אפשר להרשם לטיול שכבר עבר" });
            }

            //אי אפשר להרשם להרשם לטיול אם אין מספיק מקומות פנויים
            int registeredPeople = context.Bookings
                .Where(b => b.TripId == trip.Id && b.Status == BookingStatus.Active)
                .Sum(b => b.People);

            //כמה מקומות נשארו
            int availableSeats = trip.MaxPeople - registeredPeople;

            if (dto.People > availableSeats)
            {
                return Conflict(new
                { message = $"נשארו רק {availableSeats} מקומות פנויים בטיול" });

            }
            var booking = new Booking
            {
                UserId = dto.UserId,
                Trip = trip,
                People = dto.People,
                CreatedAt = DateTime.Now,
                Status = BookingStatus.Active
            };

            context.Add(booking);
            context.SaveChanges();

            return StatusCode(StatusCodes.Status201Created, ToDto(booking));
        }

        //ביטול הזמנה
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]         
        [ProducesResponseType(StatusCodes.Status404NotFound)]  
        [ProducesResponseType(StatusCodes.Status409Conflict)]  
        public ActionResult<BookingDto> Cancel(int id)
        {
            using var context = new DataContext();

            //מחפשים את ההזמנה
            var booking = context.Bookings
                .Include(b => b.Trip)
                .FirstOrDefault(b => b.Id == id);

            // אין הזמנה כזו - 404
            if (booking == null)
            {
                return NotFound(new { message = "ההזמנה לא נמצאה" });
            }

            // ההזמנה כבר מבוטלת - 409
            if (booking.Status == BookingStatus.Cancelled)
            {
                return Conflict(new { message = "ההזמנה כבר בוטלה" });
            }

            DateTime lastCancelDate = booking.Trip!.Date.AddDays(-CancellationDaysBeforeTrip);

            // אם עכשיו כבר אחרי התאריך האחרון - 409
            if (DateTime.Now > lastCancelDate)
            {
                return Conflict(new { message = $"אפשר לבטל רק עד {CancellationDaysBeforeTrip} ימים לפני הטיול" });
            }

            booking.Status = BookingStatus.Cancelled;
            context.SaveChanges();     

            // מחזירים 200 עם ההזמנה המעודכנת
            return Ok(ToDto(booking));
        }

        // המרה מהזמנה ל-DTO. משמשת את כל הפעולות, כדי לא לכתוב את אותו קוד פעמיים
        private static BookingDto ToDto(Booking booking)
        {
            return new BookingDto
            {
                Id = booking.Id,
                TripId = booking.TripId,
                TripName = booking.Trip!.Name,
                Destination = booking.Trip.Destination,
                TripDate = booking.Trip.Date,
                People = booking.People,
                TotalPrice = booking.TotalPrice,
                Status = booking.Status.ToString(),
                CreatedAt = booking.CreatedAt
            };
        }
    }
}