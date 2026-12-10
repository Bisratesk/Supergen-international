namespace Supergen.API.Models
{
    public class KitCategory
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }

        public ICollection<Kit> Kits { get; set; } = new List<Kit>();
    }
}