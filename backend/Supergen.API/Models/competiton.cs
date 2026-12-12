
namespace Supergen.API.Models
{
    public class Competition
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        // Tournament, League, Friendly Tournament, etc.
        public string CompetitionType { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string Status { get; set; } = "Upcoming";

        public bool IsPublished { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        public ICollection<CompetitionTeam> CompetitionTeams { get; set; }
            = new List<CompetitionTeam>();

        public ICollection<Match> Matches { get; set; }
            = new List<Match>();
    }
}
