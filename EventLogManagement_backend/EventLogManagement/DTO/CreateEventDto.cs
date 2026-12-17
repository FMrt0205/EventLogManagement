using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace EventLogManagement.DTO
{
    public class CreateEventDto
    {
        [Required]
        public string EventDescription { get; set; }
        [Required]
        public TimeOnly EventTime { get; set; }
        public string? ReportedBy { get; set; }      
        public string? ActionBy { get; set; }        
        public string? ResultBy { get; set; }
       

        public int? EventLogid { get; set; }
       
    }
}
