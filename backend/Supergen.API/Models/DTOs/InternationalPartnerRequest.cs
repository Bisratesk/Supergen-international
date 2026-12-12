
using System.ComponentModel.DataAnnotations;

namespace Supergen.API.Models.DTOs
{
    public class InternationalPartnerRequest
    {
        [Required]
        [StringLength(150)]
        public string OrganizationName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Country { get; set; } = string.Empty;

        [Required]
        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string PartnershipType { get; set; } = string.Empty;

        [Url]
        public string? WebsiteUrl { get; set; }

        [EmailAddress]
        public string? ContactEmail { get; set; }

        public string? ContactPhone { get; set; }

        public bool IsPublished { get; set; } = false;
    }
}
