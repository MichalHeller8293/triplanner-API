namespace TripPlanner.Api.Dtos
{
    public class TopTripDto
    {
        public int TripId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public int RegisteredPeople { get; set; }
    }
}