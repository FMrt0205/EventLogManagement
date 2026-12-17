using System;
using System.Collections.Generic;

namespace EventLogManagement.Models;

public partial class Role
{
    public short Roleid { get; set; }

    public string Role1 { get; set; } = null!;

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
