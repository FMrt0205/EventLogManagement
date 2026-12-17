using System;
using System.Collections.Generic;

namespace EventLogManagement.Models;

public partial class LoginHistory
{
    public int LoginHistoryId { get; set; }

    public DateTime? LoginTime { get; set; }

    public bool Success { get; set; }

    public int? Userid { get; set; }

    public virtual User? User { get; set; }
}
