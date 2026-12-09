using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace TripPlanner.Api.Models
{
    public class Trip
    {
        public int Id { get; set; }

        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Destination { get; set; } = string.Empty;

        public DateTime Date { get; set; }

        [Range(1, 60)]
        public int DurationDays { get; set; }

        [Precision(10, 2)]
        public decimal Price { get; set; }

        public int MaxPeople { get; set; }

        public string? Description { get; set; }

        public string? ImageUrl { get; set; }

        public ICollection<Tag> Tags { get; set; } = new List<Tag>();
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();

        public bool IsPast => Date < DateTime.Now;
        public DateTime EndDate => Date.AddDays(DurationDays);
    }
}