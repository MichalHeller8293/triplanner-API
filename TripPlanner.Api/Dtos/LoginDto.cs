using System.ComponentModel.DataAnnotations;

namespace TripPlanner.Api.Dtos
{
    public class LogindTO
    {
        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Password { get; set; } = string.Empty;
    }
}
