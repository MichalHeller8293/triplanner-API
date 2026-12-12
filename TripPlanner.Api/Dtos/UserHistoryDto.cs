namespace TripPlanner.Api.Dtos
{
    public class UserHistoryDto
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;

        // סיכומים - רק על הזמנות פעילות
        public int ActiveBookings { get; set; }
        public int TotalPeople { get; set; }
        public decimal TotalSpent { get; set; }

        // כל ההזמנות - גם המבוטלות
        public List<BookingDto> Bookings { get; set; } = new List<BookingDto>();
    }
}
