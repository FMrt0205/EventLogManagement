using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace EventLogManagement.Models;

public partial class NeondbContext : DbContext
{
    public NeondbContext()
    {
    }

    public NeondbContext(DbContextOptions<NeondbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Event> Events { get; set; }

    public virtual DbSet<EventLog> EventLogs { get; set; }

    public virtual DbSet<LoginHistory> LoginHistories { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Status> Statuses { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseNpgsql("Name=ConnectionStrings:DefaultConnection");
        }
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Event>(entity =>
        {
            entity.HasKey(e => e.Eventid).HasName("events_pkey");

            entity.ToTable("events");

            entity.Property(e => e.Eventid).HasColumnName("eventid");
            entity.Property(e => e.EventDescription).HasColumnName("event_description");
            entity.Property(e => e.EventLogid).HasColumnName("event_logid");
            entity.Property(e => e.EventTime).HasColumnName("event_time");
            entity.Property(e => e.EventTimestamp)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("event_timestamp");

            entity.HasOne(d => d.EventLog).WithMany(p => p.EventRows)
                .HasForeignKey(d => d.EventLogid)
                .HasConstraintName("events_event_logid_fkey");
        });

        modelBuilder.Entity<EventLog>(entity =>
        {
            entity.HasKey(e => e.EventLogid).HasName("event_log_pkey");

            entity.ToTable("event_log");

            entity.HasIndex(e => e.MatchTime, "idx_event_log_match_time");

            entity.Property(e => e.EventLogid).HasColumnName("event_logid");
            entity.Property(e => e.AwayTeam)
                .HasMaxLength(255)
                .HasColumnName("away_team");
            entity.Property(e => e.ChiefOrganizer)
                .HasMaxLength(255)
                .HasColumnName("chief_organizer");
            entity.Property(e => e.CompetitionName)
                .HasMaxLength(255)
                .HasColumnName("competition_name");
            entity.Property(e => e.DisasterSafetyOrganization)
                .HasMaxLength(255)
                .HasColumnName("disaster_safety_organization");
            entity.Property(e => e.DisasterSafetyResponsible)
                .HasMaxLength(255)
                .HasColumnName("disaster_safety_responsible");
            entity.Property(e => e.EventLogOfficerContact)
                .HasMaxLength(255)
                .HasColumnName("event_log_officer_contact");
            entity.Property(e => e.EventLogOfficerName)
                .HasMaxLength(255)
                .HasColumnName("event_log_officer_name");
            entity.Property(e => e.FinalResult).HasColumnName("final_result");
            entity.Property(e => e.HomeTeam)
                .HasMaxLength(255)
                .HasColumnName("home_team");
            entity.Property(e => e.MatchTime)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("match_time");
            entity.Property(e => e.MedicalOrganization)
                .HasMaxLength(255)
                .HasColumnName("medical_organization");
            entity.Property(e => e.MedicalResponsible)
                .HasMaxLength(255)
                .HasColumnName("medical_responsible");
            entity.Property(e => e.OrganizerName)
                .HasMaxLength(255)
                .HasColumnName("organizer_name");
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(15)
                .HasColumnName("phone_number");
            entity.Property(e => e.SecurityOfficerContact)
                .HasMaxLength(11)
                .HasColumnName("security_officer_contact");
            entity.Property(e => e.SecurityOfficerName)
                .HasMaxLength(255)
                .HasColumnName("security_officer_name");
            entity.Property(e => e.Statusid).HasColumnName("statusid");
            entity.Property(e => e.Userid).HasColumnName("userid");

            entity.HasOne(d => d.Status).WithMany(p => p.EventLogs)
                .HasForeignKey(d => d.Statusid)
                .HasConstraintName("fk_status");

            entity.HasOne(d => d.User).WithMany(p => p.EventLogs)
                .HasForeignKey(d => d.Userid)
                .HasConstraintName("fk_users_log");
        });

        modelBuilder.Entity<LoginHistory>(entity =>
        {
            entity.HasKey(e => e.LoginHistoryId).HasName("login_history_pkey");

            entity.ToTable("login_history");

            entity.Property(e => e.LoginHistoryId).HasColumnName("login_history_id");
            entity.Property(e => e.LoginTime)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("login_time");
            entity.Property(e => e.Success).HasColumnName("success");
            entity.Property(e => e.Userid).HasColumnName("userid");

            entity.HasOne(d => d.User).WithMany(p => p.LoginHistories)
                .HasForeignKey(d => d.Userid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_userid");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Roleid).HasName("roles_pkey");

            entity.ToTable("roles");

            entity.Property(e => e.Roleid)
                .ValueGeneratedNever()
                .HasColumnName("roleid");
            entity.Property(e => e.Role1)
                .HasMaxLength(10)
                .HasColumnName("role");
        });

        modelBuilder.Entity<Status>(entity =>
        {
            entity.HasKey(e => e.Statusid).HasName("status_pkey");

            entity.ToTable("status");

            entity.Property(e => e.Statusid).HasColumnName("statusid");
            entity.Property(e => e.EventLogStatus)
                .HasMaxLength(50)
                .HasColumnName("event_log_status");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Userid).HasName("users_pkey");

            entity.ToTable("Users");

            entity.HasIndex(e => e.Email, "idx_users_email");

            entity.HasIndex(e => e.Email, "users_email_key").IsUnique();

            entity.Property(e => e.Userid).HasColumnName("userid");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .HasColumnName("email");
            entity.Property(e => e.First_name)
                .HasMaxLength(50)
                .HasColumnName("first_name");
            entity.Property(e => e.Last_name)
                .HasMaxLength(50)
                .HasColumnName("last_name");
            entity.Property(e => e.Password).HasColumnName("password");
            entity.Property(e => e.Phone_number)
                .HasMaxLength(15)
                .HasColumnName("phone_number");
            entity.Property(e => e.Roleid).HasColumnName("roleid");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.Roleid)
                .HasConstraintName("fk_roles");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
