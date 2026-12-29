using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventLogManagement.Migrations
{
    public partial class AddEventLogOrganizations : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "disaster_safety_organization",
                table: "event_log",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "medical_organization",
                table: "event_log",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "disaster_safety_organization",
                table: "event_log");

            migrationBuilder.DropColumn(
                name: "medical_organization",
                table: "event_log");
        }
    }
}
