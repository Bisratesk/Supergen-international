using System.ComponentModel.DataAnnotations;

namespace Supergen.API.Models.DTOs
{
    public class OrderItemRequest
    {
        [Range(1, int.MaxValue)]
        public int KitId { get; set; }

        [Range(1, 1000)]
        public int Quantity { get; set; }
    }
}