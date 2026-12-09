namespace TripPlanner.Api.Models
{
    public class User
    {
        public int Id { get; set; }
        
        public string Name { get; set; } = string.Empty;
       
        public string FirstName { get; set; } = string.Empty;
      
        public string LastName { get; set; } = string.Empty;
      
        public string PasswordHash { get; set; } = string.Empty;
        public UserRole Role { get; set; }
        public string FullName => $"{FirstName} {LastName}";
        public List<Booking> Bookings { get; set; } = [];


    }
}
