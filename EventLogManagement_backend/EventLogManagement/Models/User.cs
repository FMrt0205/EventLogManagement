using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventLogManagement.Models;

public partial class User
{
    [Key]
    public int Userid { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string First_name { get; set; } = string.Empty;
    public string Last_name { get; set; } = string.Empty;
    public string Phone_number { get; set; } = string.Empty;
    public short Roleid { get; set; } = 2;
    public virtual ICollection<EventLog> EventLogs { get; set; } = new List<EventLog>();
    public virtual ICollection<LoginHistory> LoginHistories { get; set; } = new List<LoginHistory>();
    public virtual Role? Role { get; set; }

    [Column("passwordresettoken")]
    public string? PasswordResetToken { get; set; }

    [Column("resettokenexpires")]
    public DateTime? ResetTokenExpires { get; set; }
}
