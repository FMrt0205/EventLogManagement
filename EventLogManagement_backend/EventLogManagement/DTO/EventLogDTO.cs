namespace EventLogManagement.DTO
{
    public class EventLogDTO
    {
        public int EventLogid { get; set; }

        public string? CompetitionName { get; set; }

        public string? HomeTeam { get; set; }

        public string? AwayTeam { get; set; }

        public DateTime? MatchTime { get; set; }
        public string? FinalResult { get; set; }
        public int? Statusid { get; set; }
    }
}
