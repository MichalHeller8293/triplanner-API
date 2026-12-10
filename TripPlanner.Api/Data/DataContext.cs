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

        // hash קבוע של הסיסמה "Pass123" - משותף לכל משתמשות ה-Seed
        // נוצר פעם אחת עם BCrypt. לא קוראים כאן ל-HashPassword, כי היא נותנת ערך אחר בכל הרצה
        private const string SeedPasswordHash = "$2a$11$oaPJ65w7vYCSdSRyB21My.iqtflVyxWNF2QOBDqTDxthKUSygTI2y";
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

            SeedTripsAndTags(modelBuilder);
            SeedUsers(modelBuilder);
            SeedBookings(modelBuilder);
        }

        private static void SeedTripsAndTags(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Tag>().HasData(
                new Tag { Id = 1, Name = "משפחתי" },
                new Tag { Id = 2, Name = "קל" },
                new Tag { Id = 3, Name = "קשה" },
                new Tag { Id = 4, Name = "נגיש" },
                new Tag { Id = 5, Name = "טבע" },
                new Tag { Id = 6, Name = "תרבות" }
            );

            modelBuilder.Entity<Trip>().HasData(
                new Trip { Id = 1, Name = "טיול משפחתי בגליל", Destination = "גליל עליון", Date = new DateTime(2027, 3, 15, 8, 0, 0), DurationDays = 3, Price = 450m, MaxPeople = 30 },
                new Trip { Id = 2, Name = "מסע במדבר יהודה", Destination = "מדבר יהודה", Date = new DateTime(2027, 3, 22, 7, 0, 0), DurationDays = 2, Price = 600m, MaxPeople = 20 },
                new Trip { Id = 3, Name = "סיור בירושלים העתיקה", Destination = "ירושלים", Date = new DateTime(2027, 4, 2, 9, 0, 0), DurationDays = 1, Price = 250m, MaxPeople = 40 },
                new Trip { Id = 4, Name = "שביל ישראל בכרמל", Destination = "כרמל", Date = new DateTime(2027, 4, 10, 7, 0, 0), DurationDays = 1, Price = 180m, MaxPeople = 25 },
                new Trip { Id = 5, Name = "קיץ בכנרת", Destination = "כנרת", Date = new DateTime(2027, 7, 5, 8, 0, 0), DurationDays = 2, Price = 520m, MaxPeople = 35 },
                new Trip { Id = 6, Name = "אילת והים האדום", Destination = "אילת", Date = new DateTime(2027, 5, 12, 8, 0, 0), DurationDays = 4, Price = 1400m, MaxPeople = 50 },
                new Trip { Id = 7, Name = "מסלולי הגולן", Destination = "גולן", Date = new DateTime(2027, 5, 20, 7, 0, 0), DurationDays = 2, Price = 700m, MaxPeople = 20 },
                new Trip { Id = 8, Name = "תל אביב: אמנות ותרבות", Destination = "תל אביב", Date = new DateTime(2027, 6, 3, 10, 0, 0), DurationDays = 1, Price = 300m, MaxPeople = 30 },
                new Trip { Id = 9, Name = "טיול נגיש בעין גדי", Destination = "עין גדי", Date = new DateTime(2027, 6, 18, 8, 0, 0), DurationDays = 1, Price = 220m, MaxPeople = 25 },
                new Trip { Id = 10, Name = "ים המלח וספא", Destination = "ים המלח", Date = new DateTime(2027, 8, 9, 9, 0, 0), DurationDays = 2, Price = 800m, MaxPeople = 40 },
                new Trip { Id = 11, Name = "טיול קטן בראש הנקרה", Destination = "ראש הנקרה", Date = new DateTime(2027, 9, 1, 9, 0, 0), DurationDays = 1, Price = 400m, MaxPeople = 4 },
                new Trip { Id = 12, Name = "טיול בנגב (עבר)", Destination = "הנגב", Date = new DateTime(2026, 6, 15, 7, 0, 0), DurationDays = 3, Price = 550m, MaxPeople = 30 }
            );

            modelBuilder.Entity<Trip>()
                .HasMany(t => t.Tags)
                .WithMany(t => t.Trips)
                .UsingEntity(j => j.HasData(
                    new { TripsId = 1, TagsId = 1 }, new { TripsId = 1, TagsId = 2 }, new { TripsId = 1, TagsId = 5 },
                    new { TripsId = 2, TagsId = 3 }, new { TripsId = 2, TagsId = 5 },
                    new { TripsId = 3, TagsId = 4 }, new { TripsId = 3, TagsId = 6 },
                    new { TripsId = 4, TagsId = 3 }, new { TripsId = 4, TagsId = 5 },
                    new { TripsId = 5, TagsId = 1 }, new { TripsId = 5, TagsId = 2 },
                    new { TripsId = 6, TagsId = 1 }, new { TripsId = 6, TagsId = 2 },
                    new { TripsId = 7, TagsId = 3 }, new { TripsId = 7, TagsId = 5 },
                    new { TripsId = 8, TagsId = 4 }, new { TripsId = 8, TagsId = 6 },
                    new { TripsId = 9, TagsId = 2 }, new { TripsId = 9, TagsId = 4 }, new { TripsId = 9, TagsId = 5 },
                    new { TripsId = 10, TagsId = 1 }, new { TripsId = 10, TagsId = 2 },
                    new { TripsId = 11, TagsId = 2 },
                    new { TripsId = 12, TagsId = 3 }, new { TripsId = 12, TagsId = 5 }
                ));
        }

        // Seed של משתמשות: מנהלת אחת ושלוש משתמשות רגילות
        // לכולן אותה סיסמה: Pass123
        private static void SeedUsers(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasData(
                // משתמשת 1 - המנהלת. הדרך היחידה ליצור Admin, כי בהרשמה תמיד נוצר User
                new User { Id = 1, Name = "admin", FirstName = "מנהלת", LastName = "המערכת", PasswordHash = SeedPasswordHash, Role = UserRole.Admin },

                // משתמשות רגילות
                new User { Id = 2, Name = "dana", FirstName = "דנה", LastName = "כהן", PasswordHash = SeedPasswordHash, Role = UserRole.User },
                new User { Id = 3, Name = "noa", FirstName = "נועה", LastName = "לוי", PasswordHash = SeedPasswordHash, Role = UserRole.User },
                new User { Id = 4, Name = "yael", FirstName = "יעל", LastName = "מזרחי", PasswordHash = SeedPasswordHash, Role = UserRole.User }
            );

        }

             // Seed של הזמנות. כל הזמנה נבחרה כדי לבדוק משהו מסוים
             // yael (משתמשת 4) בכוונה בלי הזמנות - בשביל הדוח users/inactive
        private static void SeedBookings(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Booking>().HasData(
                // 1. dana - גליל, 2 אנשים. חוסמת עדכון ומחיקה של טיול 1
                new Booking { Id = 1, UserId = 2, TripId = 1, People = 2, CreatedAt = new DateTime(2026, 11, 20, 10, 0, 0), Status = BookingStatus.Active },

                // 2. dana - אילת, 6 אנשים. הזמנת קבוצה: בודקת את הנחת ה-10%
                new Booking { Id = 2, UserId = 2, TripId = 6, People = 6, CreatedAt = new DateTime(2026, 11, 25, 12, 0, 0), Status = BookingStatus.Active },

                // 3. dana - הנגב, טיול שכבר היה. בשביל דוח ההיסטוריה
                new Booking { Id = 3, UserId = 2, TripId = 12, People = 2, CreatedAt = new DateTime(2026, 5, 10, 9, 0, 0), Status = BookingStatus.Active },

                // 4. noa - גליל, 3 אנשים. עוד הזמנה לאותו יעד - בשביל הדוח עם GroupBy
                new Booking { Id = 4, UserId = 3, TripId = 1, People = 3, CreatedAt = new DateTime(2026, 11, 22, 18, 0, 0), Status = BookingStatus.Active },

                // 5. noa - ראש הנקרה (MaxPeople = 4), 3 אנשים. נשאר מקום אחד בלבד - לבדיקת הקיבולת
                new Booking { Id = 5, UserId = 3, TripId = 11, People = 3, CreatedAt = new DateTime(2026, 12, 1, 14, 0, 0), Status = BookingStatus.Active },

                // 6. noa - מדבר יהודה, מבוטלת. לא נספרת בקיבולת ובדוחות,
                //    PUT לטיול 2 מותר, אבל DELETE נחסם, ו-noa יכולה להירשם שוב
                new Booking { Id = 6, UserId = 3, TripId = 2, People = 2, CreatedAt = new DateTime(2026, 11, 28, 11, 0, 0), Status = BookingStatus.Cancelled }
            );
        }
    }
    }
