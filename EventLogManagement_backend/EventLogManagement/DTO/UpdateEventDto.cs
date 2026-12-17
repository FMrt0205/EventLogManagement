namespace EventLogManagement.DTO
{
    public class UpdateEventDto
    {
        public int Eventid { get; set; }
        public string? EventDescription { get; set; }

        public TimeOnly? EventTime { get; set; }
        public int? EventLogid { get; set; }

        public string? ReportedBy { get; set; }      
        public string? ActionBy { get; set; }        
        public string? ResultBy { get; set; }
    }
}
