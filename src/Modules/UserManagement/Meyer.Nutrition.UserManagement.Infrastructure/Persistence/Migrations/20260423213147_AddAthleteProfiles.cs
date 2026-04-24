using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Meyer.Nutrition.UserManagement.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAthleteProfiles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "athlete_profiles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    Sport = table.Column<int>(type: "integer", nullable: false),
                    Intensity = table.Column<int>(type: "integer", nullable: false),
                    Objective = table.Column<int>(type: "integer", nullable: false),
                    WeightKg = table.Column<decimal>(type: "numeric", nullable: false),
                    HeightCm = table.Column<decimal>(type: "numeric", nullable: false),
                    IsMale = table.Column<bool>(type: "boolean", nullable: false),
                    AgeYears = table.Column<int>(type: "integer", nullable: false),
                    CoachUserId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_athlete_profiles", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_athlete_profiles_CoachUserId",
                table: "athlete_profiles",
                column: "CoachUserId");

            migrationBuilder.CreateIndex(
                name: "IX_athlete_profiles_UserId",
                table: "athlete_profiles",
                column: "UserId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "athlete_profiles");
        }
    }
}
