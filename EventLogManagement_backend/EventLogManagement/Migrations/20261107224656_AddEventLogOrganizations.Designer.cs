using System;
using EventLogManagement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace EventLogManagement.Migrations
{
    [DbContext(typeof(NeondbContext))]
    [Migration("20261107224656_AddEventLogOrganizations")]
    partial class AddEventLogOrganizations
    {
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "10.0.5")
                .HasAnnotation("Relational:MaxIdentifierLength", 63);

            NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns(modelBuilder);

            modelBuilder.Entity("EventLogManagement.Models.Event", b =>
                {
                    b.Property<int>("Eventid")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("integer")
                        .HasColumnName("eventid");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<int>("Eventid"));

                    b.Property<string>("ActionBy")
                        .HasColumnType("text");

                    b.Property<string>("EventDescription")
                        .HasColumnType("text")
                        .HasColumnName("event_description");

                    b.Property<int?>("EventLogid")
                        .HasColumnType("integer")
                        .HasColumnName("event_logid");

                    b.Property<TimeOnly?>("EventTime")
                        .HasColumnType("time without time zone")
                        .HasColumnName("event_time");

                    b.Property<DateTime?>("EventTimestamp")
                        .HasColumnType("timestamp without time zone")
                        .HasColumnName("event_timestamp");

                    b.Property<string>("ReportedBy")
                        .HasColumnType("text");

                    b.Property<string>("ResultBy")
                        .HasColumnType("text");

                    b.HasKey("Eventid")
                        .HasName("events_pkey");

                    b.HasIndex("EventLogid");

                    b.ToTable("events", (string)null);
                });

            modelBuilder.Entity("EventLogManagement.Models.EventLog", b =>
                {
                    b.Property<int>("EventLogid")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("integer")
                        .HasColumnName("event_logid");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<int>("EventLogid"));

                    b.Property<string>("AwayTeam")
                        .IsRequired()
                        .HasMaxLength(255)
                        .HasColumnType("character varying(255)")
                        .HasColumnName("away_team");

                    b.Property<string>("ChiefOrganizer")
                        .HasMaxLength(255)
                        .HasColumnType("character varying(255)")
                        .HasColumnName("chief_organizer");

                    b.Property<string>("CompetitionName")
                        .IsRequired()
                        .HasMaxLength(255)
                        .HasColumnType("character varying(255)")
                        .HasColumnName("competition_name");

                    b.Property<string>("DisasterSafetyOrganization")
                        .HasMaxLength(255)
                        .HasColumnType("character varying(255)")
                        .HasColumnName("disaster_safety_organization");

                    b.Property<string>("DisasterSafetyResponsible")
                        .HasMaxLength(255)
                        .HasColumnType("character varying(255)")
                        .HasColumnName("disaster_safety_responsible");

                    b.Property<string>("EventLogOfficerContact")
                        .HasMaxLength(255)
                        .HasColumnType("character varying(255)")
                        .HasColumnName("event_log_officer_contact");

                    b.Property<string>("EventLogOfficerName")
                        .HasMaxLength(255)
                        .HasColumnType("character varying(255)")
                        .HasColumnName("event_log_officer_name");

                    b.Property<string>("FinalResult")
                        .HasColumnType("text")
                        .HasColumnName("final_result");

                    b.Property<string>("HomeTeam")
                        .IsRequired()
                        .HasMaxLength(255)
                        .HasColumnType("character varying(255)")
                        .HasColumnName("home_team");

                    b.Property<DateTime>("MatchTime")
                        .HasColumnType("timestamp without time zone")
                        .HasColumnName("match_time");

                    b.Property<string>("MedicalOrganization")
                        .HasMaxLength(255)
                        .HasColumnType("character varying(255)")
                        .HasColumnName("medical_organization");

                    b.Property<string>("MedicalResponsible")
                        .HasMaxLength(255)
                        .HasColumnType("character varying(255)")
                        .HasColumnName("medical_responsible");

                    b.Property<string>("OrganizerName")
                        .HasMaxLength(255)
                        .HasColumnType("character varying(255)")
                        .HasColumnName("organizer_name");

                    b.Property<string>("PhoneNumber")
                        .HasMaxLength(15)
                        .HasColumnType("character varying(15)")
                        .HasColumnName("phone_number");

                    b.Property<string>("SecurityOfficerContact")
                        .HasMaxLength(11)
                        .HasColumnType("character varying(11)")
                        .HasColumnName("security_officer_contact");

                    b.Property<string>("SecurityOfficerName")
                        .HasMaxLength(255)
                        .HasColumnType("character varying(255)")
                        .HasColumnName("security_officer_name");

                    b.Property<int?>("Statusid")
                        .HasColumnType("integer")
                        .HasColumnName("statusid");

                    b.Property<int?>("Userid")
                        .HasColumnType("integer")
                        .HasColumnName("userid");

                    b.HasKey("EventLogid")
                        .HasName("event_log_pkey");

                    b.HasIndex("Statusid");

                    b.HasIndex("Userid");

                    b.HasIndex(new[] { "MatchTime" }, "idx_event_log_match_time");

                    b.ToTable("event_log", (string)null);
                });

            modelBuilder.Entity("EventLogManagement.Models.LoginHistory", b =>
                {
                    b.Property<int>("LoginHistoryId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("integer")
                        .HasColumnName("login_history_id");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<int>("LoginHistoryId"));

                    b.Property<DateTime?>("LoginTime")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("timestamp without time zone")
                        .HasColumnName("login_time")
                        .HasDefaultValueSql("CURRENT_TIMESTAMP");

                    b.Property<bool>("Success")
                        .HasColumnType("boolean")
                        .HasColumnName("success");

                    b.Property<int?>("Userid")
                        .HasColumnType("integer")
                        .HasColumnName("userid");

                    b.HasKey("LoginHistoryId")
                        .HasName("login_history_pkey");

                    b.HasIndex("Userid");

                    b.ToTable("login_history", (string)null);
                });

            modelBuilder.Entity("EventLogManagement.Models.Role", b =>
                {
                    b.Property<short>("Roleid")
                        .HasColumnType("smallint")
                        .HasColumnName("roleid");

                    b.Property<string>("Role1")
                        .IsRequired()
                        .HasMaxLength(10)
                        .HasColumnType("character varying(10)")
                        .HasColumnName("role");

                    b.HasKey("Roleid")
                        .HasName("roles_pkey");

                    b.ToTable("roles", (string)null);
                });

            modelBuilder.Entity("EventLogManagement.Models.Status", b =>
                {
                    b.Property<int>("Statusid")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("integer")
                        .HasColumnName("statusid");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<int>("Statusid"));

                    b.Property<string>("EventLogStatus")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("character varying(50)")
                        .HasColumnName("event_log_status");

                    b.HasKey("Statusid")
                        .HasName("status_pkey");

                    b.ToTable("status", (string)null);
                });

            modelBuilder.Entity("EventLogManagement.Models.User", b =>
                {
                    b.Property<int>("Userid")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("integer")
                        .HasColumnName("userid");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<int>("Userid"));

                    b.Property<string>("Email")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("character varying(150)")
                        .HasColumnName("email");

                    b.Property<string>("First_name")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("character varying(50)")
                        .HasColumnName("first_name");

                    b.Property<string>("Last_name")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("character varying(50)")
                        .HasColumnName("last_name");

                    b.Property<string>("Password")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("password");

                    b.Property<string>("PasswordResetToken")
                        .HasColumnType("text")
                        .HasColumnName("passwordresettoken");

                    b.Property<string>("Phone_number")
                        .IsRequired()
                        .HasMaxLength(15)
                        .HasColumnType("character varying(15)")
                        .HasColumnName("phone_number");

                    b.Property<DateTime?>("ResetTokenExpires")
                        .HasColumnType("timestamp with time zone")
                        .HasColumnName("resettokenexpires");

                    b.Property<short>("Roleid")
                        .HasColumnType("smallint")
                        .HasColumnName("roleid");

                    b.HasKey("Userid")
                        .HasName("users_pkey");

                    b.HasIndex("Roleid");

                    b.HasIndex(new[] { "Email" }, "idx_users_email");

                    b.HasIndex(new[] { "Email" }, "users_email_key")
                        .IsUnique();

                    b.ToTable("Users", (string)null);
                });

            modelBuilder.Entity("EventLogManagement.Models.Event", b =>
                {
                    b.HasOne("EventLogManagement.Models.EventLog", "EventLog")
                        .WithMany("EventRows")
                        .HasForeignKey("EventLogid")
                        .HasConstraintName("events_event_logid_fkey");

                    b.Navigation("EventLog");
                });

            modelBuilder.Entity("EventLogManagement.Models.EventLog", b =>
                {
                    b.HasOne("EventLogManagement.Models.Status", "Status")
                        .WithMany("EventLogs")
                        .HasForeignKey("Statusid")
                        .HasConstraintName("fk_status");

                    b.HasOne("EventLogManagement.Models.User", "User")
                        .WithMany("EventLogs")
                        .HasForeignKey("Userid")
                        .HasConstraintName("fk_users_log");

                    b.Navigation("Status");

                    b.Navigation("User");
                });

            modelBuilder.Entity("EventLogManagement.Models.LoginHistory", b =>
                {
                    b.HasOne("EventLogManagement.Models.User", "User")
                        .WithMany("LoginHistories")
                        .HasForeignKey("Userid")
                        .OnDelete(DeleteBehavior.Cascade)
                        .HasConstraintName("fk_userid");

                    b.Navigation("User");
                });

            modelBuilder.Entity("EventLogManagement.Models.User", b =>
                {
                    b.HasOne("EventLogManagement.Models.Role", "Role")
                        .WithMany("Users")
                        .HasForeignKey("Roleid")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_roles");

                    b.Navigation("Role");
                });

            modelBuilder.Entity("EventLogManagement.Models.EventLog", b =>
                {
                    b.Navigation("EventRows");
                });

            modelBuilder.Entity("EventLogManagement.Models.Role", b =>
                {
                    b.Navigation("Users");
                });

            modelBuilder.Entity("EventLogManagement.Models.Status", b =>
                {
                    b.Navigation("EventLogs");
                });

            modelBuilder.Entity("EventLogManagement.Models.User", b =>
                {
                    b.Navigation("EventLogs");

                    b.Navigation("LoginHistories");
                });
#pragma warning restore 612, 618
        }
    }
}
