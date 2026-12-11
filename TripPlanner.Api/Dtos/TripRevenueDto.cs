namespace TripPlanner.Api.Dtos
{
    public class TripRevenueDto
    {
        public int TripId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public int RegisteredPeople { get; set; }
        public decimal Revenue { get; set; }
        public decimal NetRevenue { get; set; }

    }
}