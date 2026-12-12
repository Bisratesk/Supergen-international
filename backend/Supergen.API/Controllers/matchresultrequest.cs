using System.ComponentModel.DataAnnotations;

namespace Supergen.API.Models.DTOs
{
    public class MatchResultRequest
    {
        [Required]
        [Range(0, 1000)]
        public int HomeScore { get; set; }

        [Required]
        [Range(0, 1000)]
        public int AwayScore { get; set; }
    }
}