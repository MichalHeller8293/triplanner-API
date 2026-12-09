using System.ComponentModel.DataAnnotations;

namespace TripPlanner.Api.Dtos
{
    public class BookingCreateDto
    {
        [Range(1, int.MaxValue)]
        public int UserId { get; set; }

        [Range(1, int.MaxValue)]
        public int TripId { get; set; }

        [Range(1, 10)]
        public int People { get; set; }
    }
}
