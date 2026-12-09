using System.ComponentModel.DataAnnotations;

namespace TripPlanner.Api.Models
{
    public class User
    {
        public int Id { get; set; }
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;
        [MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;
        [MaxLength (50)]
        public string LastName { get; set; } = string.Empty;
        [MaxLength(100)]
        public string PasswordHash { get; set; } = string.Empty;
        public UserRole Role { get; set; }
        public string FullName => $"{FirstName} {LastName}";
        public List<Booking> Bookings { get; set; } = [];


    }
}
