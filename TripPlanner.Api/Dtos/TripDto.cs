namespace TripPlanner.Api.Dtos
{
    public class TripDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public int DurationDays { get; set; }
        public DateTime EndDate { get; set; }
        public decimal Price { get; set; }
        public int MaxPeople { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public List<string> Tags { get; set; } = new List<string>();
        public int RegisteredCount { get; set; }
        public int AvailableSeats { get; set; }
        public bool IsPast { get; set; }

    }
}
