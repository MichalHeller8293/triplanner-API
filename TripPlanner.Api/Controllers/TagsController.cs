using Microsoft.AspNetCore.Mvc;
using TripPlanner.Api.Data;
using TripPlanner.Api.Dtos;
using TripPlanner.Api.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace TripPlanner.Api.Controllers
{
    // בקר לניהול תגיות של טיולים
    [Route("api/[controller]")]
    [ApiController]
    public class TagsController : ControllerBase
    {
        // GET: api/tags - החזרת כל התגיות לפי סדר אלפביתי
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult<List<TagDto>> Get()
        {
            using var context = new DataContext();

            // מחזירים DTO בלבד כדי לא לחשוף את ישות מסד הנתונים
            var tags = context.Tags
            .OrderBy(t => t.Name)
            .Select(t => new TagDto 
            { 
                Id = t.Id, 
                Name = t.Name 
            })
            .ToList();

            return Ok(tags);
        }

        // GET: api/tags/5 - החזרת תגית לפי מזהה
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<TagDto> Get(int id)
        {
            using var context = new DataContext();

            // מחפשים את התגית ומחזירים 404 אם היא לא קיימת
            var tag = context.Tags.FirstOrDefault(t => t.Id == id);
            if (tag == null)
            {
                return NotFound(new { message = "התגית לא נמצאה" });
            }

            var result = new TagDto { Id = tag.Id, Name = tag.Name };
            return Ok(result);
        }

        // POST: api/tags - יצירת תגית חדשה
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public ActionResult<TagDto> Post([FromBody] TagCreateDto dto)
        {
            using var context = new DataContext();

            // מנקים רווחים ומוודאים שאין תגית עם אותו שם
            string name = dto.Name.Trim();

            bool exists = context.Tags.Any(t => t.Name == name);

            if (exists)
            {
                return Conflict(new { message = "תגית בשם הזה כבר קיימת" });
            }

            var tag = new Tag { Name = name };
            context.Add(tag);
            context.SaveChanges();

            var result = new TagDto { Id = tag.Id, Name = tag.Name };
            return StatusCode(StatusCodes.Status201Created, result);

        }
        // DELETE: api/tags/5 - מחיקת תגית
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Delete(int id)
        {
            using var context = new DataContext();

            // מחפשים את התגית לפני המחיקה
            var tag = context.Tags.FirstOrDefault(t => t.Id == id);
            if(tag == null)
            {
                return NotFound(new { message = "התגית לא נמצאה" });
            }

            context.Tags.Remove(tag);
            context.SaveChanges();

            return NoContent();
        }
    }
}
