using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripPlanner.Api.Data;             
using TripPlanner.Api.Dtos;             
using TripPlanner.Api.Models;            

namespace TripPlanner.Api.Controllers
{
    // הכתובת: api/users
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        
        // הרשמה של משתמש חדש
        // הכתובת: POST api/users
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]      
        [ProducesResponseType(StatusCodes.Status400BadRequest)]   
        [ProducesResponseType(StatusCodes.Status409Conflict)]     
        public ActionResult<UserDto> Register([FromBody] RegisterDto dto)
        {
            // פותחים חיבור למסד
            using var context = new DataContext();

            // בדיקה: האם שם המשתמש כבר תפוס
            bool nameTaken = context.Users.Any(u => u.Name == dto.Name);
            if (nameTaken)
            {
                // 409 = התנגשות: יש כבר משתמש עם השם הזה
                return Conflict(new { message = "שם המשתמש כבר קיים" });
            }

            // הצפנת הסיסמה
            // הופכים את הסיסמה הרגילה לגרסה מוצפנת. את הסיסמה עצמה לא שומרים בשום מקום
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            // יצירת המשתמש
            var user = new User
            {
                Name = dto.Name,                   
                FirstName = dto.FirstName,         
                LastName = dto.LastName,           
                PasswordHash = passwordHash,       
                Role = UserRole.User               
            };

            // שמירה במסד
            context.Add(user);         
            context.SaveChanges();     

            // 
            return StatusCode(StatusCodes.Status201Created, ToDto(user));
        }



        // התחברות
        // הכתובת: POST api/login
        [HttpPost("/api/login")]
        [ProducesResponseType(StatusCodes.Status200OK)]             
        [ProducesResponseType(StatusCodes.Status400BadRequest)]     
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]   
        public ActionResult<UserDto> Login([FromBody] LoginDto dto)
        {
            // פותחים חיבור למסד
            using var context = new DataContext();

            //  מחפשים משתמש עם השם הזה
            var user = context.Users
                .AsNoTracking()
                .FirstOrDefault(u => u.Name == dto.Name);

            //בודקים: יש משתמש? והסיסמה נכונה
            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            {
                return Unauthorized(new { message = "שם משתמש או סיסמה שגויים" });
            }

            return Ok(ToDto(user));
        }

        // כל המשתמשים
        // הכתובת: GET api/users
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]  
        public ActionResult<List<UserDto>> GetAll()
        // אין פרמטרים: לא צריך שום מידע מהבקשה כדי להחזיר את כולם
        {
            // פותחים חיבור למסד
            using var context = new DataContext();

            // מביאים את כל המשתמשים.
            var users = context.Users
                .AsNoTracking()
                .ToList();

            // הופכים כל משתמש ל-DTO ומחזירים 200
            var result = users.Select(u => ToDto(u)).ToList();
            return Ok(result);
        }

        // משתמש אחד לפי מספר
        // הכתובת: GET api/users/3
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]         // תיעוד: 200 - נמצא
        [ProducesResponseType(StatusCodes.Status404NotFound)]   // תיעוד: 404 - אין משתמש כזה
        public ActionResult<UserDto> GetById(int id)
        {
            // פותחים חיבור למסד
            using var context = new DataContext();

            var user = context.Users
                .AsNoTracking()
                .FirstOrDefault(u => u.Id == id);

            // אם לא נמצא - 404
            if (user == null)
            {
                return NotFound(new { message = "המשתמש לא נמצא" });
            }

            // נמצא - מחזירים 200 עם ה-DTO
            return Ok(ToDto(user));
        }


        //דוח: משתמשות לא פעילות
        [HttpGet("inactive")]
        [ProducesResponseType(StatusCodes.Status200OK)]   
        public ActionResult<List<UserDto>> GetInactive()
        {
            // פותחים חיבור למסד
            using var context = new DataContext();

            var users = context.Users
                .AsNoTracking()                     // רק קוראות
                .Where(u => u.Role == UserRole.User // רק משתמשות רגילות
                    && !u.Bookings.Any(b => b.Status == BookingStatus.Active)) // ואין להן אף הזמנה פעילה
                .OrderBy(u => u.Name)               // מסודר לפי שם משתמש
                .ToList();                          // רק כאן השאילתה נשלחת למסד

            // הופכים כל משתמשת ל-DTO ומחזירים 200
            var result = users.Select(u => ToDto(u)).ToList();
            return Ok(result);
        }


        // דוח: היסטוריית ההזמנות של משתמשת
        [HttpGet("{id}/history")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<UserHistoryDto> GetHistory(int id)
        {
            using var context = new DataContext();

            // שלוש רמות: המשתמשת -> ההזמנות שלה -> הטיול של כל הזמנה
            var user = context.Users
                .AsNoTracking()
                .Include(u => u.Bookings)
                .ThenInclude(b => b.Trip)
                .FirstOrDefault(u => u.Id == id);

            if (user == null)
            {
                return NotFound(new { message = "המשתמש לא נמצא" });
            }

            // לסיכומים - רק ההזמנות הפעילות
            var activeBookings = user.Bookings
                .Where(b => b.Status == BookingStatus.Active)
                .ToList();

            var history = new UserHistoryDto
            {
                UserId = user.Id,
                FullName = user.FullName,
                ActiveBookings = activeBookings.Count,
                TotalPeople = activeBookings.Sum(b => b.People),
                TotalSpent = activeBookings.Sum(b => b.TotalPrice),

                // כל ההזמנות, מהטיול המאוחר למוקדם
                Bookings = user.Bookings
                    .OrderByDescending(b => b.Trip!.Date)
                    .Select(b => BookingsController.ToDto(b))
                    .ToList()
            };

            return Ok(history);
        }

        // פונקציית עזר: הופכת משתמש (User) ל-UserDto
        // נשתמש בה גם בהתחברות ובשליפת משתמשים
        private static UserDto ToDto(User user)
        {
            return new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                FullName = user.FullName,           
                Role = user.Role.ToString()  
            };
        }
    }
}