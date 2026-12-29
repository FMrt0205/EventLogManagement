using EventLogManagement.Models;

namespace EventLogManagement.Services;

    public class EventLogValidatorService : IEventLogValidatorService
{
        public static bool IsEventTimeInWindow(TimeOnly eventTime, DateTime matchTime)
        {
            var elapsed = eventTime.ToTimeSpan() - matchTime.TimeOfDay;
            if (elapsed < TimeSpan.Zero)
                elapsed += TimeSpan.FromHours(24);
            return elapsed <= TimeSpan.FromHours(4);
        }

        public bool IsLogValidForArchive(EventLog log)
        {
        return !string.IsNullOrWhiteSpace(log.FinalResult) &&
               !string.IsNullOrWhiteSpace(log.ChiefOrganizer) &&
               !string.IsNullOrWhiteSpace(log.MedicalResponsible) &&
               !string.IsNullOrWhiteSpace(log.CompetitionName) &&
               !string.IsNullOrWhiteSpace(log.HomeTeam) &&
               !string.IsNullOrWhiteSpace(log.AwayTeam) &&
               log.MatchTime != default &&
               !string.IsNullOrWhiteSpace(log.PhoneNumber) &&
               !string.IsNullOrWhiteSpace(log.SecurityOfficerContact) &&
               !string.IsNullOrWhiteSpace(log.SecurityOfficerName) &&
               !string.IsNullOrWhiteSpace(log.OrganizerName) &&
               !string.IsNullOrWhiteSpace(log.EventLogOfficerName) &&
               !string.IsNullOrWhiteSpace(log.EventLogOfficerContact) &&
               !string.IsNullOrWhiteSpace(log.DisasterSafetyResponsible) &&
               !string.IsNullOrWhiteSpace(log.MedicalOrganization) &&
               !string.IsNullOrWhiteSpace(log.DisasterSafetyOrganization);

        }
    }
