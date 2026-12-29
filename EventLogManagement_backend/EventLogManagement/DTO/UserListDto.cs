namespace EventLogManagement.DTO
{
    public class UserListDto
    {
        public int Userid { get; set; }
        public string Email { get; set; } = "";
        public string First_name { get; set; } = "";
        public string Last_name { get; set; } = "";
        public string? Phone_number { get; set; }
        public int? Roleid { get; set; }
    }
}
