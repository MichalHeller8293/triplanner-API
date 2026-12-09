using System.ComponentModel.DataAnnotations;

namespace TripPlanner.Api.Dtos
{
    public class TripUpdateDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Destination { get; set; } = string.Empty;

        [Required]
        public DateTime Date { get; set; }

        [Range(1, 60)]
        public int DurationDays { get; set; }

        [Range(0, 100000)]
        public decimal Price { get; set; }

        [Range(1, 500)]
        public int MaxPeople { get; set; }

        [MaxLength(1000)]
        public string? Description { get; set; }

        [MaxLength(500)]
        public string? ImageUrl { get; set; }

        public List<int> TagIds { get; set; } = new List<int>();
    }
}
