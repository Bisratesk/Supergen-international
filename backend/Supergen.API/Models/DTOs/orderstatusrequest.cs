using System.ComponentModel.DataAnnotations;

namespace Supergen.API.Models.DTOs
{
    public class OrderStatusRequest
    {
        [Required]
        [RegularExpression(
            "^(Pending|Confirmed|Rejected|Fulfilled)$")]
        public string Status { get; set; } = "Pending";
    }
}