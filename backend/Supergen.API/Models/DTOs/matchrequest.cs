
using System.ComponentModel.DataAnnotations;

namespace Supergen.API.Models.DTOs
{
    public class MatchRequest
    {
        [Required]
        public int CompetitionId { get; set; }

        [Required]
        public int HomeTeamId { get; set; }

        [Required]
        public int AwayTeamId { get; set; }

        public DateTime ScheduledDate { get; set; }

        [Required]
        [StringLength(200)]
        public string Venue { get; set; } = string.Empty;

        [Range(0, 1000)]
        public int? HomeScore { get; set; }

        [Range(0, 1000)]
        public int? AwayScore { get; set; }

        [Required]
        [RegularExpression("^(Scheduled|Live|Completed|Postponed|Cancelled)$")]
        public string Status { get; set; } = "Scheduled";

        [StringLength(100)]
        public string? Round { get; set; }
    }
}
