
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportswear.API.Data;
using Sportswear.API.Models;

namespace Sportswear.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly SportswearDbContext _context;

        public ProductsController(SportswearDbContext context)
        {
            _context = context;
        }

        // GET: api/products
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts(
            [FromQuery] int? categoryId)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .Where(p => p.IsActive);

            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            var products = await query.ToListAsync();

            return Ok(products);
        }
    }
}
