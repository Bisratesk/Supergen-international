
using System.ComponentModel.DataAnnotations;

namespace Sportswear.API.DTOs
{
    public class CreatePurchaseRequestDto
    {
        [Required]
        [StringLength(100)]
        public string CustomerName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Phone]
        public string Phone { get; set; } = string.Empty;

        [StringLength(150)]
        public string Organization { get; set; } = string.Empty;

        [Required]
        [Range(1, int.MaxValue)]
        public int ProductId { get; set; }

        [Range(1, 10000)]
        public int Quantity { get; set; }

        [StringLength(50)]
        public string PreferredSize { get; set; } = string.Empty;

        [StringLength(1000)]
        public string AdditionalRequirements { get; set; } = string.Empty;
    }
}
