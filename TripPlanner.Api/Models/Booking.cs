namespace TripPlanner.Api.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int TripId { get; set; }
        public int People { get; set; }
        public DateTime CreatedAt { get; set; }
        public BookingStatus Status { get; set; }
        public User? User { get; set; }// המשתמש שביצע את ההזמנה
        public Trip? Trip { get; set; }//הטיול שהוזמן
    }
}
