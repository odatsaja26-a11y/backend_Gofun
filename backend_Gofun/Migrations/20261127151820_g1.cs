using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace backend_Gofun.Migrations;

/// <inheritdoc />
public partial class _20261127151820_g1 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Experiences",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Category = table.Column<string>(type: "nvarchar(max)", nullable: false),
                City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Price = table.Column<long>(type: "bigint", nullable: false),
                MoodTag = table.Column<string>(type: "nvarchar(max)", nullable: false),
                RatingAverage = table.Column<double>(type: "float", nullable: false),
                ReviewsCount = table.Column<long>(type: "bigint", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Experiences", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Lookups",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                MajorCode = table.Column<int>(type: "int", nullable: false),
                MinorCode = table.Column<int>(type: "int", nullable: false),
                Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Lookups", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                IsAdmin = table.Column<bool>(type: "bit", nullable: false),
                BirthDay = table.Column<long>(type: "bigint", nullable: false),
                BirthMonth = table.Column<long>(type: "bigint", nullable: false),
                BirthYear = table.Column<long>(type: "bigint", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Bookings",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                GuestsCount = table.Column<long>(type: "bigint", nullable: false),
                TotalPrice = table.Column<long>(type: "bigint", nullable: false),
                Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                SpecialNotes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                UserId = table.Column<long>(type: "bigint", nullable: true),
                ExperienceId = table.Column<long>(type: "bigint", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Bookings", x => x.Id);
                table.ForeignKey(
                    name: "FK_Bookings_Experiences_ExperienceId",
                    column: x => x.ExperienceId,
                    principalTable: "Experiences",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_Bookings_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "Reviews",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Rating = table.Column<long>(type: "bigint", nullable: false),
                Comment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                IsFeatured = table.Column<bool>(type: "bit", nullable: false),
                UserId = table.Column<long>(type: "bigint", nullable: true),
                ExperienceId = table.Column<long>(type: "bigint", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Reviews", x => x.Id);
                table.ForeignKey(
                    name: "FK_Reviews_Experiences_ExperienceId",
                    column: x => x.ExperienceId,
                    principalTable: "Experiences",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_Reviews_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "TripPlans",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Mood = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DaysCount = table.Column<long>(type: "bigint", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                Budget = table.Column<long>(type: "bigint", nullable: false),
                UserId = table.Column<long>(type: "bigint", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TripPlans", x => x.Id);
                table.ForeignKey(
                    name: "FK_TripPlans_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "Destinations",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                DayNumber = table.Column<long>(type: "bigint", nullable: false),
                OrderIndex = table.Column<long>(type: "bigint", nullable: false),
                CustomActivityTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                TripPlanId = table.Column<long>(type: "bigint", nullable: false),
                ExperienceId = table.Column<long>(type: "bigint", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Destinations", x => x.Id);
                table.ForeignKey(
                    name: "FK_Destinations_Experiences_ExperienceId",
                    column: x => x.ExperienceId,
                    principalTable: "Experiences",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_Destinations_TripPlans_TripPlanId",
                    column: x => x.TripPlanId,
                    principalTable: "TripPlans",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.InsertData(
            table: "Lookups",
            columns: new[] { "Id", "MajorCode", "MinorCode", "Name" },
            values: new object[,]
            {
                { 1L, 0, 0, "Pending" },
                { 2L, 0, 1, "Confirmed" },
                { 3L, 0, 2, "Cancelled" },
                { 4L, 0, 3, "Completed" },
                { 5L, 1, 0, "Adventure" },
                { 6L, 1, 1, "EcoTourism" },
                { 7L, 1, 2, "Culture" },
                { 8L, 1, 3, "Diving" },
                { 9L, 1, 4, "FoodAndRelax" },
                { 10L, 2, 0, "Relaxed" },
                { 11L, 2, 1, "Adventurous " },
                { 12L, 2, 2, "Family" },
                { 13L, 2, 3, "Youth" },
                { 14L, 2, 4, "FoodAndRelax" },
                { 15L, 3, 0, "Amman" },
                { 16L, 3, 1, "Irbid" },
                { 17L, 3, 2, "Ajloun" },
                { 18L, 3, 3, "Jerash" },
                { 19L, 3, 4, "Aqaba" },
                { 20L, 3, 5, "WadiRum" },
                { 21L, 3, 6, "Petra" },
                { 22L, 3, 7, "DeadSea " }
            });

        migrationBuilder.CreateIndex(
            name: "IX_Bookings_ExperienceId",
            table: "Bookings",
            column: "ExperienceId");

        migrationBuilder.CreateIndex(
            name: "IX_Bookings_UserId",
            table: "Bookings",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_Destinations_ExperienceId",
            table: "Destinations",
            column: "ExperienceId");

        migrationBuilder.CreateIndex(
            name: "IX_Destinations_TripPlanId",
            table: "Destinations",
            column: "TripPlanId");

        migrationBuilder.CreateIndex(
            name: "IX_Reviews_ExperienceId",
            table: "Reviews",
            column: "ExperienceId");

        migrationBuilder.CreateIndex(
            name: "IX_Reviews_UserId",
            table: "Reviews",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_TripPlans_UserId",
            table: "TripPlans",
            column: "UserId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Bookings");

        migrationBuilder.DropTable(
            name: "Destinations");

        migrationBuilder.DropTable(
            name: "Lookups");

        migrationBuilder.DropTable(
            name: "Reviews");

        migrationBuilder.DropTable(
            name: "TripPlans");

        migrationBuilder.DropTable(
            name: "Experiences");

        migrationBuilder.DropTable(
            name: "Users");
    }
}
