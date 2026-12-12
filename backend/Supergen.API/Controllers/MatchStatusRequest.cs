using System.ComponentModel.DataAnnotations;

namespace Supergen.API.Models.DTOs
{
    public class MatchStatusRequest
    {
        [Required]
        [RegularExpression("^(Scheduled|Live|Completed|Postponed|Cancelled)$")]
        public string Status { get; set; } = "Scheduled";
    }
}