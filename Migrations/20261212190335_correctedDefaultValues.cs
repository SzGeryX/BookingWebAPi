using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BookingWebAPi.Migrations
{
    /// <inheritdoc />
    public partial class correctedDefaultValues : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Guests",
                columns: new[] { "Id", "Email", "Name", "PhoneNumber", "RegisteredAt" },
                values: new object[,]
                {
                    { 1, "john.doe@example.com", "John Doe", "123-456-7890", new DateTime(2026, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "maria.garcia@example.com", "Maria Garcia", "234-555-0142", new DateTime(2026, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, "liam.oconnor@example.com", "Liam O'Connor", "345-555-0178", new DateTime(2026, 2, 3, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, "aisha.khan@example.com", "Aisha Khan", "456-555-0113", new DateTime(2026, 2, 18, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, "kenji.tanaka@example.com", "Kenji Tanaka", "567-555-0196", new DateTime(2026, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 6, "sofia.rossi@example.com", "Sofia Rossi", "678-555-0127", new DateTime(2026, 3, 30, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 7, "david.nowak@example.com", "David Nowak", "789-555-0164", new DateTime(2026, 4, 12, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 8, "emma.johansson@example.com", "Emma Johansson", "890-555-0135", new DateTime(2026, 5, 2, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "RoomTypes",
                columns: new[] { "Id", "Capacity", "Description", "Name", "PricePerNight" },
                values: new object[,]
                {
                    { 1, 1, null, "Egyágyas szoba", 10000.0 },
                    { 2, 2, null, "Kétágyas szoba", 15000.0 },
                    { 3, 3, null, "Háromágyas szoba", 20000.0 }
                });

            migrationBuilder.InsertData(
                table: "Room",
                columns: new[] { "Id", "Floor", "IsActive", "Number", "RoomTypeId" },
                values: new object[,]
                {
                    { 1, 1, true, 101, 1 },
                    { 2, 1, true, 102, 2 },
                    { 3, 1, true, 103, 3 },
                    { 4, 1, true, 104, 2 },
                    { 5, 1, true, 105, 3 },
                    { 6, 2, true, 201, 1 },
                    { 7, 2, true, 202, 2 },
                    { 8, 2, false, 203, 3 }
                });

            migrationBuilder.InsertData(
                table: "Bookings",
                columns: new[] { "Id", "CheckInDate", "CheckOutDate", "CreatedAt", "GuestId", "NumberOfGuests", "RoomId", "Status", "TotalPrice" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, 1, "kijelentkezett", 40000.0 },
                    { 2, new DateTime(2026, 7, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 7, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 6, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 2, 2, "kijelentkezett", 60000.0 },
                    { 3, new DateTime(2026, 8, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 8, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 7, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 3, 3, "kijelentkezett", 60000.0 },
                    { 4, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 9, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 8, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 2, 4, "kijelentkezett", 30000.0 },
                    { 5, new DateTime(2026, 10, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, 7, "kijelentkezett", 75000.0 },
                    { 6, new DateTime(2026, 11, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 3, 5, "kijelentkezett", 60000.0 },
                    { 7, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 3, 5, "bejelentkezett", 200000.0 },
                    { 8, new DateTime(2026, 12, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 1, 6, "bejelentkezett", 70000.0 },
                    { 9, new DateTime(2027, 1, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2027, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, 2, 2, "megerősített", 60000.0 },
                    { 10, new DateTime(2027, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2027, 2, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, 2, 3, "megerősített", 140000.0 },
                    { 11, new DateTime(2027, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2027, 3, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1, 4, "függő", 30000.0 },
                    { 12, new DateTime(2027, 4, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2027, 4, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 2, 7, "függő", 60000.0 },
                    { 13, new DateTime(2027, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2027, 1, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1, 1, "lemondott", 30000.0 },
                    { 14, new DateTime(2026, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 2, 2, "lemondott", 75000.0 }
                });

            migrationBuilder.InsertData(
                table: "Reviews",
                columns: new[] { "Id", "BookingId", "Comment", "CreatedAt", "Rating" },
                values: new object[,]
                {
                    { 1, 1, "Tiszta szoba, kedves személyzet.", new DateTime(2026, 6, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 2, 2, "Nagyon jól éreztük magunkat.", new DateTime(2026, 7, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 5 },
                    { 3, 3, "A szoba rendben volt, de kicsit zajos.", new DateTime(2026, 8, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 3 },
                    { 4, 4, null, new DateTime(2026, 9, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 5 },
                    { 5, 5, "Kényelmes ágy, jó reggel.", new DateTime(2026, 10, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 4 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Room",
                keyColumn: "Id",
                keyValue: 8);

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
                table: "Guests",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Room",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Room",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Room",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Room",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Room",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Room",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Room",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "RoomTypes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "RoomTypes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "RoomTypes",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
