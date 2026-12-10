namespace TripPlanner.Api.Dtos
{
    public class DestinationStatDto
    {
        public string Destination { get; set; } = string.Empty;
        public int BookingsCount { get; set; }
        public int RegisteredPeople { get; set; }
    }
}