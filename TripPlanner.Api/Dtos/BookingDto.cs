namespace TripPlanner.Api.Dtos
{
    public class BookingDto
    {
        public int Id { get; set; }

        public int TripId { get; set; }
        public string TripName { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public DateTime TripDate { get; set; }

        public int People { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
