using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TripPlanner.Api.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Tags",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "משפחתי" },
                    { 2, "קל" },
                    { 3, "קשה" },
                    { 4, "נגיש" },
                    { 5, "טבע" },
                    { 6, "תרבות" }
                });

            migrationBuilder.InsertData(
                table: "Trips",
                columns: new[] { "Id", "Date", "Description", "Destination", "DurationDays", "ImageUrl", "MaxPeople", "Name", "Price" },
                values: new object[,]
                {
                    { 1, new DateTime(2027, 3, 15, 8, 0, 0, 0, DateTimeKind.Unspecified), null, "גליל עליון", 3, null, 30, "טיול משפחתי בגליל", 450m },
                    { 2, new DateTime(2027, 3, 22, 7, 0, 0, 0, DateTimeKind.Unspecified), null, "מדבר יהודה", 2, null, 20, "מסע במדבר יהודה", 600m },
                    { 3, new DateTime(2027, 4, 2, 9, 0, 0, 0, DateTimeKind.Unspecified), null, "ירושלים", 1, null, 40, "סיור בירושלים העתיקה", 250m },
                    { 4, new DateTime(2027, 4, 10, 7, 0, 0, 0, DateTimeKind.Unspecified), null, "כרמל", 1, null, 25, "שביל ישראל בכרמל", 180m },
                    { 5, new DateTime(2027, 7, 5, 8, 0, 0, 0, DateTimeKind.Unspecified), null, "כנרת", 2, null, 35, "קיץ בכנרת", 520m },
                    { 6, new DateTime(2027, 5, 12, 8, 0, 0, 0, DateTimeKind.Unspecified), null, "אילת", 4, null, 50, "אילת והים האדום", 1400m },
                    { 7, new DateTime(2027, 5, 20, 7, 0, 0, 0, DateTimeKind.Unspecified), null, "גולן", 2, null, 20, "מסלולי הגולן", 700m },
                    { 8, new DateTime(2027, 6, 3, 10, 0, 0, 0, DateTimeKind.Unspecified), null, "תל אביב", 1, null, 30, "תל אביב: אמנות ותרבות", 300m },
                    { 9, new DateTime(2027, 6, 18, 8, 0, 0, 0, DateTimeKind.Unspecified), null, "עין גדי", 1, null, 25, "טיול נגיש בעין גדי", 220m },
                    { 10, new DateTime(2027, 8, 9, 9, 0, 0, 0, DateTimeKind.Unspecified), null, "ים המלח", 2, null, 40, "ים המלח וספא", 800m },
                    { 11, new DateTime(2027, 9, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), null, "ראש הנקרה", 1, null, 4, "טיול קטן בראש הנקרה", 400m },
                    { 12, new DateTime(2026, 6, 15, 7, 0, 0, 0, DateTimeKind.Unspecified), null, "הנגב", 3, null, 30, "טיול בנגב (עבר)", 550m }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "FirstName", "LastName", "Name", "PasswordHash", "Role" },
                values: new object[,]
                {
                    { 1, "מנהלת", "המערכת", "admin", "$2a$11$oaPJ65w7vYCSdSRyB21My.iqtflVyxWNF2QOBDqTDxthKUSygTI2y", "Admin" },
                    { 2, "דנה", "כהן", "dana", "$2a$11$oaPJ65w7vYCSdSRyB21My.iqtflVyxWNF2QOBDqTDxthKUSygTI2y", "User" },
                    { 3, "נועה", "לוי", "noa", "$2a$11$oaPJ65w7vYCSdSRyB21My.iqtflVyxWNF2QOBDqTDxthKUSygTI2y", "User" },
                    { 4, "יעל", "מזרחי", "yael", "$2a$11$oaPJ65w7vYCSdSRyB21My.iqtflVyxWNF2QOBDqTDxthKUSygTI2y", "User" }
                });

            migrationBuilder.InsertData(
                table: "Bookings",
                columns: new[] { "Id", "CreatedAt", "People", "Status", "TripId", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 20, 10, 0, 0, 0, DateTimeKind.Unspecified), 2, "Active", 1, 2 },
                    { 2, new DateTime(2026, 11, 25, 12, 0, 0, 0, DateTimeKind.Unspecified), 6, "Active", 6, 2 },
                    { 3, new DateTime(2026, 5, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), 2, "Active", 12, 2 },
                    { 4, new DateTime(2026, 11, 22, 18, 0, 0, 0, DateTimeKind.Unspecified), 3, "Active", 1, 3 },
                    { 5, new DateTime(2026, 12, 1, 14, 0, 0, 0, DateTimeKind.Unspecified), 3, "Active", 11, 3 },
                    { 6, new DateTime(2026, 11, 28, 11, 0, 0, 0, DateTimeKind.Unspecified), 2, "Cancelled", 2, 3 }
                });

            migrationBuilder.InsertData(
                table: "TagTrip",
                columns: new[] { "TagsId", "TripsId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 1, 5 },
                    { 1, 6 },
                    { 1, 10 },
                    { 2, 1 },
                    { 2, 5 },
                    { 2, 6 },
                    { 2, 9 },
                    { 2, 10 },
                    { 2, 11 },
                    { 3, 2 },
                    { 3, 4 },
                    { 3, 7 },
                    { 3, 12 },
                    { 4, 3 },
                    { 4, 8 },
                    { 4, 9 },
                    { 5, 1 },
                    { 5, 2 },
                    { 5, 4 },
                    { 5, 7 },
                    { 5, 9 },
                    { 5, 12 },
                    { 6, 3 },
                    { 6, 8 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "TagTrip",
                keyColumns: new[] { "TagsId", "TripsId" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "TagTrip",
                keyColumns: new[] { "TagsId", "TripsId" },
                keyValues: new object[] { 1, 5 });

            migrationBuilder.DeleteData(
                table: "TagTrip",
                keyColumns: new[] { "TagsId", "TripsId" },
                keyValues: new object[] { 1, 6 });

            migrationBuilder.DeleteData(
                table: "TagTrip",
                keyColumns: new[] { "TagsId", "TripsId" },
                keyValues: new object[] { 1, 10 });

            migrationBuilder.DeleteData(
                table: "TagTrip",
                keyColumns: new[] { "TagsId", "TripsId" },
                keyValues: new object[] { 2, 1 });

            migrationBuilder.DeleteData(
                table: "TagTrip",
                keyColumns: new[] { "TagsId", "TripsId" },
                keyValues: new object[] { 2, 5 });

            migrationBuilder.DeleteData(
                table: "TagTrip",
                keyColumns: new[] { "TagsId", "TripsId" },
                keyValues: new object[] { 2, 6 });

            migrationBuilder.DeleteData(
                table: "TagTrip",
                keyColumns: new[] { "TagsId", "TripsId" },
                keyValues: new object[] { 2, 9 });

            migrationBuilder.DeleteData(
                table: "TagTrip",
                keyColumns: new[] { "TagsId", "TripsId" },
                keyValues: new object[] { 2, 10 });

            migrationBuilder.DeleteData(
                table: "TagTrip",
                keyColumns: new[] { "TagsId", "TripsId" },
                keyValues: new object[] { 2, 11 });

            migrationBuilder.DeleteData(
                table: "TagTrip",
                keyColumns: new[] { "TagsId", "TripsId" },
                keyValues: new object[] { 3, 2 });

            migrationBuilder.DeleteData(
                table: "TagTrip",
                keyColumns: new[] { "TagsId", "TripsId" },
                keyValues: new object[] { 3, 4 });

            migrationBuilder.DeleteData(
                table: "TagTrip",
                keyColumns: new[] { "TagsId", "TripsId" },
                keyValues: new object[] { 3, 7 });

            migrationBuilder.DeleteData(
                table: "TagTrip",
                keyColumns: new[] { "TagsId", "TripsId" },
                keyValues: new object[] { 3, 12 });

            migrationBuilder.DeleteData(
                table: "TagTrip",
                keyColumns: new[] { "TagsId", "TripsId" },
                keyValues: new object[] { 4, 3 });

            migrationBuilder.DeleteData(
                table: "TagTrip",
                keyColumns: new[] { "TagsId", "TripsId" },
                keyValues: new object[] { 4, 8 });

            migrationBuilder.DeleteData(
                table: "TagTrip",
                keyColumns: new[] { "TagsId", "TripsId" },
                keyValues: new object[] { 4, 9 });

            migrationBuilder.DeleteData(
                table: "TagTrip",
                keyColumns: new[] { "TagsId", "TripsId" },
                keyValues: new object[] { 5, 1 });

            migrationBuilder.DeleteData(
                table: "TagTrip",
                keyColumns: new[] { "TagsId", "TripsId" },
                keyValues: new object[] { 5, 2 });

            migrationBuilder.DeleteData(
                table: "TagTrip",
                keyColumns: new[] { "TagsId", "TripsId" },
                keyValues: new object[] { 5, 4 });

            migrationBuilder.DeleteData(
                table: "TagTrip",
                keyColumns: new[] { "TagsId", "TripsId" },
                keyValues: new object[] { 5, 7 });

            migrationBuilder.DeleteData(
                table: "TagTrip",
                keyColumns: new[] { "TagsId", "TripsId" },
                keyValues: new object[] { 5, 9 });

            migrationBuilder.DeleteData(
                table: "TagTrip",
                keyColumns: new[] { "TagsId", "TripsId" },
                keyValues: new object[] { 5, 12 });

            migrationBuilder.DeleteData(
                table: "TagTrip",
                keyColumns: new[] { "TagsId", "TripsId" },
                keyValues: new object[] { 6, 3 });

            migrationBuilder.DeleteData(
                table: "TagTrip",
                keyColumns: new[] { "TagsId", "TripsId" },
                keyValues: new object[] { 6, 8 });

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Tags",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Tags",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Tags",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Tags",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Tags",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Tags",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
