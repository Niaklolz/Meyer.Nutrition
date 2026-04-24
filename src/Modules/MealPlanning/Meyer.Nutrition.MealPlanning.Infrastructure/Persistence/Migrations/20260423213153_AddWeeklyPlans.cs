using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Meyer.Nutrition.MealPlanning.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddWeeklyPlans : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "weekly_plans",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AthleteUserId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    WeekStart = table.Column<DateOnly>(type: "date", nullable: false),
                    MealsJson = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_weekly_plans", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_weekly_plans_AthleteUserId_WeekStart",
                table: "weekly_plans",
                columns: new[] { "AthleteUserId", "WeekStart" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "weekly_plans");
        }
    }
}
