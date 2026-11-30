using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CareerAdvisor.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class ExpandCareerProfileGuidance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "CareerProfiles",
                type: "TEXT",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "EducationPathways",
                table: "CareerProfiles",
                type: "TEXT",
                nullable: false,
                defaultValueSql: "'[]'");

            migrationBuilder.AddColumn<string>(
                name: "EntranceExams",
                table: "CareerProfiles",
                type: "TEXT",
                nullable: false,
                defaultValueSql: "'[]'");

            migrationBuilder.AddColumn<string>(
                name: "LearningResources",
                table: "CareerProfiles",
                type: "TEXT",
                nullable: false,
                defaultValueSql: "'[]'");

            migrationBuilder.AddColumn<string>(
                name: "OutlookSummary",
                table: "CareerProfiles",
                type: "TEXT",
                maxLength: 600,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Recommended10Plus2Stream",
                table: "CareerProfiles",
                type: "TEXT",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TypicalTimeline",
                table: "CareerProfiles",
                type: "TEXT",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "WhoItSuits",
                table: "CareerProfiles",
                type: "TEXT",
                maxLength: 600,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Category",
                table: "CareerProfiles");

            migrationBuilder.DropColumn(
                name: "EducationPathways",
                table: "CareerProfiles");

            migrationBuilder.DropColumn(
                name: "EntranceExams",
                table: "CareerProfiles");

            migrationBuilder.DropColumn(
                name: "LearningResources",
                table: "CareerProfiles");

            migrationBuilder.DropColumn(
                name: "OutlookSummary",
                table: "CareerProfiles");

            migrationBuilder.DropColumn(
                name: "Recommended10Plus2Stream",
                table: "CareerProfiles");

            migrationBuilder.DropColumn(
                name: "TypicalTimeline",
                table: "CareerProfiles");

            migrationBuilder.DropColumn(
                name: "WhoItSuits",
                table: "CareerProfiles");
        }
    }
}
