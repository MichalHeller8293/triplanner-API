using Microsoft.EntityFrameworkCore;
using TripPlanner.Api.Models;

namespace TripPlanner.Api.Data
{
    public class DataContext : DbContext
    {
        //טבלאות 
        public DbSet<Trip> Trips { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Booking> Bookings { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder
                .UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=TripPlannerDb;Trusted_Connection=True;TrustServerCertificate=True")
                .LogTo(Console.WriteLine, Microsoft.Extensions.Logging.LogLevel.Information);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            //user
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Name)
                .IsUnique();

            modelBuilder.Entity<User>().Property(u => u.Name).HasMaxLength(50);
            modelBuilder.Entity<User>().Property(u => u.FirstName).HasMaxLength(50);
            modelBuilder.Entity<User>().Property(u => u.LastName).HasMaxLength(50);
            modelBuilder.Entity<User>().Property(u => u.PasswordHash).HasMaxLength(100);

            modelBuilder.Entity<User>()
             .Property(u => u.Role)
             .HasConversion<string>()
             .HasMaxLength(20);

            //booking
            modelBuilder.Entity<Booking>()
               .Property(b => b.Status)
               .HasConversion<string>()
               .HasMaxLength(20);

            //trip
            modelBuilder.Entity<Trip>().Property(t => t.Name).HasMaxLength(100);
            modelBuilder.Entity<Trip>().Property(t => t.Destination).HasMaxLength(100);
            modelBuilder.Entity<Trip>().Property(t => t.Description).HasMaxLength(1000);
            modelBuilder.Entity<Trip>().Property(t => t.ImageUrl).HasMaxLength(500);
            modelBuilder.Entity<Trip>().Property(t => t.Price).HasPrecision(10, 2);

            //tag
            modelBuilder.Entity<Tag>().Property(t => t.Name).HasMaxLength(50);
        }
    }
}