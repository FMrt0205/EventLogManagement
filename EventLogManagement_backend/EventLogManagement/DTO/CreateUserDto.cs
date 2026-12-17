namespace EventLogManagement.DTO
{
    public class CreateUserDto
    {
        public string email { get; set; } = string.Empty;
        public string password { get; set; } = string.Empty;
        public string first_name { get; set; } = string.Empty;
        public string last_name { get; set; } = string.Empty;
        public string phone_number { get; set; } = string.Empty;
        public short roleid { get; set; } = 2;
    }
}
