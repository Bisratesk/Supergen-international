namespace Supergen.API.Models
{
    public class Application
    {
        public int Id { get; set; }

        public int CandidateId { get; set; }

        public string Status { get; set; } = "Pending";

        public string? AdminNotes { get; set; }

        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

        public Candidate? Candidate { get; set; }

        public Video? Video { get; set; }

        public int? ScholarshipId { get; set; }

        public Scholarship? Scholarship { get; set; }
    }
}