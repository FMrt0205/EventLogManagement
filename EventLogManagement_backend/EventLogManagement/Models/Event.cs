using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace EventLogManagement.Models;

public partial class Event
{
    public int Eventid { get; set; }

    public string? EventDescription { get; set; }

    public TimeOnly? EventTime { get; set; }

    public DateTime? EventTimestamp { get; set; }
    
    public string? ReportedBy { get; set; }
    
    public string? ActionBy { get; set; }        
    public string? ResultBy { get; set; }

    public int? EventLogid { get; set; }
    [JsonIgnore]
    public virtual EventLog? EventLog { get; set; }
}
