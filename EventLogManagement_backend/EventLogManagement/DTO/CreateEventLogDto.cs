using EventLogManagement.Models;
using System.ComponentModel.DataAnnotations;

namespace EventLogManagement.DTO
{
    public class CreateEventLogDto
    {
        [Required]
        public string CompetitionName { get; set; }
        [Required]
        public string HomeTeam { get; set; }

        [Required]
        public string AwayTeam { get; set; }

        public DateTime MatchTime { get; set; }

        public string? SecurityOfficerName { get; set; }

        public string? SecurityOfficerContact { get; set; }

        public string? OrganizerName { get; set; }

        public string? ChiefOrganizer { get; set; }

        public string? EventLogOfficerName { get; set; }

        public string? EventLogOfficerContact { get; set; }

        public string? MedicalOrganization { get; set; }

        public string? MedicalResponsible { get; set; }

        public string? DisasterSafetyOrganization { get; set; }

        public string? DisasterSafetyResponsible { get; set; }

        public string? PhoneNumber { get; set; }
        public string? FinalResult { get; set; }
        public List<CreateEventDto> EventRows { get; set; } = new List<CreateEventDto>();

    }
}
