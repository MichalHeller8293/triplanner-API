using Microsoft.AspNetCore.Mvc;
using TripPlanner.Api.Data;
using TripPlanner.Api.Dtos;
using TripPlanner.Api.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace TripPlanner.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TagsController : ControllerBase
    {
        // GET: api/<TagsController>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult<List<TagDto>> Get()
        {
            using var context = new DataContext();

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

        // GET api/<TagsController>/5
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<TagDto> Get(int id)
        {
            using var context = new DataContext();

            var tag = context.Tags.FirstOrDefault(t => t.Id == id);
            if (tag == null)
            {
                return NotFound(new { message = "התגית לא נמצאה" });
            }

            var result = new TagDto { Id = tag.Id, Name = tag.Name };
            return Ok(result);
        }

        // POST api/<TagsController>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public ActionResult<TagDto> Post([FromBody] TagCreateDto dto)
        {
            using var context = new DataContext();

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
        // DELETE api/<TagsController>/5
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Delete(int id)
        {
            using var context = new DataContext();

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
