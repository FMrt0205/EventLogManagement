using System;
using System.Collections.Generic;

namespace EventLogManagement.Models;

public partial class EventLog
{
    public int EventLogid { get; set; }

    public string CompetitionName { get; set; }

    public string HomeTeam { get; set; }

    public string AwayTeam { get; set; }

    public DateTime MatchTime { get; set; }

    public string? SecurityOfficerName { get; set; }

    public string? SecurityOfficerContact { get; set; }

    public string? OrganizerName { get; set; }

    public string? ChiefOrganizer { get; set; }

    public string? EventLogOfficerName { get; set; }

    public string? EventLogOfficerContact { get; set; }

    public string? MedicalOrganization { get; set; }

    public string? MedicalResponsible { get; set; }

    public string? DisasterSafetyOrganization { get; set; }

    public string? DisasterSafetyResponsible { get; set; }

    public string? PhoneNumber { get; set; }
    public string? FinalResult { get; set; }

    public int? Statusid { get; set; }

    public int? Userid { get; set; }

    public virtual ICollection<Event> EventRows { get; set; } = new List<Event>();

    public virtual Status? Status { get; set; }

    public virtual User? User { get; set; }
}
