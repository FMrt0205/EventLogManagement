using System;
using System.Collections.Generic;

namespace EventLogManagement.Models;

public partial class Status
{
    public int Statusid { get; set; }

    public string EventLogStatus { get; set; } = null!;

    public virtual ICollection<EventLog> EventLogs { get; set; } = new List<EventLog>();
}
