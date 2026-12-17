namespace EventLogManagement.DTO
{
    public class ResetPasswordDto
    {
        public string token { get; set; } = string.Empty;
        public string newPassword { get; set; } = string.Empty;
    }
}
