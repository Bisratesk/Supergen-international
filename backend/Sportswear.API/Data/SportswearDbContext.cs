
using Microsoft.EntityFrameworkCore;
using Sportswear.API.Models;

namespace Sportswear.API.Data
{
    public class SportswearDbContext : DbContext
    {
        public SportswearDbContext(
            DbContextOptions<SportswearDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }

        public DbSet<Product> Products { get; set; }

        public DbSet<PurchaseRequest> PurchaseRequests { get; set; }
    }
}
