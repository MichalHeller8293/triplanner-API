using System.ComponentModel.DataAnnotations;

namespace TripPlanner.Api.Dtos
{
    public class TagCreateDto
    {
        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

    }
}
