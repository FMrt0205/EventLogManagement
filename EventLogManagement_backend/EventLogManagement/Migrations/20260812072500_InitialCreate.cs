using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace EventLogManagement.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "roles",
                columns: table => new
                {
                    roleid = table.Column<short>(type: "smallint", nullable: false),
                    role = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("roles_pkey", x => x.roleid);
                });

            migrationBuilder.CreateTable(
                name: "status",
                columns: table => new
                {
                    statusid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    event_log_status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("status_pkey", x => x.statusid);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    userid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    password = table.Column<string>(type: "text", nullable: false),
                    first_name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    last_name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    phone_number = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: false),
                    roleid = table.Column<short>(type: "smallint", nullable: false),
                    passwordresettoken = table.Column<string>(type: "text", nullable: true),
                    resettokenexpires = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("users_pkey", x => x.userid);
                    table.ForeignKey(
                        name: "fk_roles",
                        column: x => x.roleid,
                        principalTable: "roles",
                        principalColumn: "roleid",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "event_log",
                columns: table => new
                {
                    event_logid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    competition_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    home_team = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    away_team = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    match_time = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    security_officer_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    security_officer_contact = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: true),
                    organizer_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    chief_organizer = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    event_log_officer_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    event_log_officer_contact = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    medical_responsible = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    disaster_safety_responsible = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    phone_number = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    final_result = table.Column<string>(type: "text", nullable: true),
                    statusid = table.Column<int>(type: "integer", nullable: true),
                    userid = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("event_log_pkey", x => x.event_logid);
                    table.ForeignKey(
                        name: "fk_status",
                        column: x => x.statusid,
                        principalTable: "status",
                        principalColumn: "statusid");
                    table.ForeignKey(
                        name: "fk_users_log",
                        column: x => x.userid,
                        principalTable: "Users",
                        principalColumn: "userid");
                });

            migrationBuilder.CreateTable(
                name: "login_history",
                columns: table => new
                {
                    login_history_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    login_time = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP"),
                    success = table.Column<bool>(type: "boolean", nullable: false),
                    userid = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("login_history_pkey", x => x.login_history_id);
                    table.ForeignKey(
                        name: "fk_userid",
                        column: x => x.userid,
                        principalTable: "Users",
                        principalColumn: "userid",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "events",
                columns: table => new
                {
                    eventid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    event_description = table.Column<string>(type: "text", nullable: true),
                    event_time = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    event_timestamp = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    ReportedBy = table.Column<string>(type: "text", nullable: true),
                    ActionBy = table.Column<string>(type: "text", nullable: true),
                    ResultBy = table.Column<string>(type: "text", nullable: true),
                    event_logid = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("events_pkey", x => x.eventid);
                    table.ForeignKey(
                        name: "events_event_logid_fkey",
                        column: x => x.event_logid,
                        principalTable: "event_log",
                        principalColumn: "event_logid");
                });

            migrationBuilder.CreateIndex(
                name: "idx_event_log_match_time",
                table: "event_log",
                column: "match_time");

            migrationBuilder.CreateIndex(
                name: "IX_event_log_statusid",
                table: "event_log",
                column: "statusid");

            migrationBuilder.CreateIndex(
                name: "IX_event_log_userid",
                table: "event_log",
                column: "userid");

            migrationBuilder.CreateIndex(
                name: "IX_events_event_logid",
                table: "events",
                column: "event_logid");

            migrationBuilder.CreateIndex(
                name: "IX_login_history_userid",
                table: "login_history",
                column: "userid");

            migrationBuilder.CreateIndex(
                name: "idx_users_email",
                table: "Users",
                column: "email");

            migrationBuilder.CreateIndex(
                name: "IX_Users_roleid",
                table: "Users",
                column: "roleid");

            migrationBuilder.CreateIndex(
                name: "users_email_key",
                table: "Users",
                column: "email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "events");

            migrationBuilder.DropTable(
                name: "login_history");

            migrationBuilder.DropTable(
                name: "event_log");

            migrationBuilder.DropTable(
                name: "status");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "roles");
        }
    }
}
