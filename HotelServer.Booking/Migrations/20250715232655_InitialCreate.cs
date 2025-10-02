using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace HotelServer.Booking.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "conf");

            migrationBuilder.CreateTable(
                name: "BookingRecords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ClientId = table.Column<int>(type: "integer", nullable: false),
                    CheckInDate = table.Column<DateTime>(type: "timestamp with time zone", maxLength: 20, nullable: false),
                    CheckOutDate = table.Column<DateTime>(type: "timestamp with time zone", maxLength: 20, nullable: false),
                    Status = table.Column<string>(type: "text", nullable: false),
                    NumOfGuests = table.Column<int>(type: "integer", nullable: false),
                    RoomId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookingRecords", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ConferenceRoomBookings",
                schema: "conf",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ClientId = table.Column<int>(type: "integer", nullable: false),
                    StartTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EndTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    GuestsCount = table.Column<int>(type: "integer", nullable: false),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now() at time zone 'utc'"),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConferenceRoomBookings", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BookingRecords_ClientId",
                table: "BookingRecords",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceRoomBookings_ClientId",
                schema: "conf",
                table: "ConferenceRoomBookings",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceRoomBookings_EndTime",
                schema: "conf",
                table: "ConferenceRoomBookings",
                column: "EndTime");

            migrationBuilder.CreateIndex(
                name: "IX_ConferenceRoomBookings_StartTime",
                schema: "conf",
                table: "ConferenceRoomBookings",
                column: "StartTime");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BookingRecords");

            migrationBuilder.DropTable(
                name: "ConferenceRoomBookings",
                schema: "conf");
        }
    }
}
