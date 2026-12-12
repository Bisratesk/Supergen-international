
namespace Supergen.API.Models
{
    public class Match
    {
        public int Id { get; set; }

        public int CompetitionId { get; set; }

        public Competition? Competition { get; set; }

        public int HomeTeamId { get; set; }

        public Team? HomeTeam { get; set; }

        public int AwayTeamId { get; set; }

        public Team? AwayTeam { get; set; }

        public DateTime ScheduledDate { get; set; }

        public string Venue { get; set; } = string.Empty;

        public int? HomeScore { get; set; }

        public int? AwayScore { get; set; }

        // Scheduled, Live, Completed, Postponed, Cancelled
        public string Status { get; set; } = "Scheduled";

        public string? Round { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }
    }
}
