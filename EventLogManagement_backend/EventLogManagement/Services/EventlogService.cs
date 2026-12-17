using EventLogManagement.Enum;
using EventLogManagement.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;


namespace EventLogManagement.Services
{
    public class eventlogservice
    {
        private readonly NeondbContext _context;

        public eventlogservice(NeondbContext context)
        {
            _context = context;
        }
        public  EventLogManagement.Models.EventLog getbyid(int id)
        {
            return  _context.EventLogs.FirstOrDefault(e => e.EventLogid == id);

        }

        public int GetStatus(DateTime matchtime)
        {
            
            var now = DateTime.Now;
            var start = matchtime.AddHours(-2);
            var end = matchtime.AddHours(2);

            
            if (now >= start && now<=end) return 2;
            if (now > end) return 3;
            else { return 1; }
            
           

        }

        public int GetTargetStatus(EventLogManagement.Models.EventLog log, int? currentStatusid)
        {
            if (currentStatusid == 4)
                return IsLogValidForArchive(log) ? 3 : 4;

            var timeStatus = GetStatus(log.MatchTime);
            if (timeStatus == 3)
                return IsLogValidForArchive(log) ? 3 : 4;

            return timeStatus;
        }

        public static bool IsEventTimeInWindow(TimeOnly eventTime, DateTime matchTime)
        {
            var elapsed = eventTime.ToTimeSpan() - matchTime.TimeOfDay;
            if (elapsed < TimeSpan.Zero)
                elapsed += TimeSpan.FromHours(24);
            return elapsed <= TimeSpan.FromHours(4);
        }

        public bool CanEditData(EventLogManagement.Models.EventLog eventlog)
        {
            return eventlog.Statusid == 1 ||
                   eventlog.Statusid == 2 ||
                   eventlog.Statusid == 4;
        }

        public bool CanAddEvents(EventLogManagement.Models.EventLog eventlog)
        {
            return eventlog.Statusid == 2 || eventlog.Statusid == 4;
        }

        public bool CanRemoveEventlog(EventLogManagement.Models.EventLog eventlog) {
        if(eventlog.Statusid == 3) { return false; }
        else { return true; }
        }
        public bool IsLogValidForArchive(EventLogManagement.Models.EventLog log){
            return !string.IsNullOrWhiteSpace(log.FinalResult) &&
           !string.IsNullOrWhiteSpace(log.ChiefOrganizer) &&
           !string.IsNullOrWhiteSpace(log.MedicalResponsible)&&
           !string.IsNullOrWhiteSpace(log.CompetitionName) &&
           !string.IsNullOrWhiteSpace(log.HomeTeam) &&
           !string.IsNullOrWhiteSpace(log.AwayTeam) &&
           log.MatchTime != default(DateTime) &&
           !string.IsNullOrWhiteSpace(log.PhoneNumber) &&
              !string.IsNullOrWhiteSpace(log.SecurityOfficerContact) &&
                !string.IsNullOrWhiteSpace(log.SecurityOfficerName) &&
                !string.IsNullOrWhiteSpace(log.OrganizerName) &&
                !string.IsNullOrWhiteSpace(log.EventLogOfficerName) &&
                !string.IsNullOrWhiteSpace(log.EventLogOfficerContact) &&
                !string.IsNullOrWhiteSpace(log.DisasterSafetyResponsible);



        }
            
           
        


    }


}
