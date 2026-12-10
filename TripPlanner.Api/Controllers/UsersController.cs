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