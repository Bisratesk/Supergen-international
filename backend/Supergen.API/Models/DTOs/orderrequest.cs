using System.ComponentModel.DataAnnotations;

namespace Supergen.API.Models.DTOs
{
    public class OrderRequest
    {
        [Required]
        [StringLength(150)]
        public string CustomerName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string CustomerEmail { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string CustomerPhone { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string DeliveryAddress { get; set; } = string.Empty;

        [Required]
        [MinLength(1)]
        public List<OrderItemRequest> Items { get; set; }
            = new List<OrderItemRequest>();
    }
}