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

       
        // הנחת קבוצה: מ-5 אנשים ומעלה, 10 אחוז הנחה
        private const int GroupDiscountMinPeople = 5;
        private const decimal GroupDiscountRate = 0.10m;

        public decimal TotalPrice
        {
            get
            {
                if (Trip == null)
                {
                    return 0;
                }

                decimal total = Trip.Price * People;

                if (People >= GroupDiscountMinPeople)
                {
                    total = total * (1 - GroupDiscountRate);
                }

                return total;
            }
        }
    }

}
