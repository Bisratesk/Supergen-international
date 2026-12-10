
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportswear.API.Data;
using Sportswear.API.DTOs;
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
                query = query.Where(
                    p => p.CategoryId == categoryId.Value);
            }

            var products = await query.ToListAsync();

            return Ok(products);
        }

        // GET: api/products/1
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(
                    p => p.Id == id && p.IsActive);

            if (product == null)
            {
                return NotFound(new
                {
                    message = "Product not found."
                });
            }

            return Ok(product);
        }

        // POST: api/products
        [HttpPost]
        public async Task<ActionResult<Product>> CreateProduct(
            ProductDto request)
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(
                    c => c.Id == request.CategoryId && c.IsActive);

            if (category == null)
            {
                return BadRequest(new
                {
                    message = "The selected category does not exist or is inactive."
                });
            }

            var product = new Product
            {
                Name = request.Name,
                Description = request.Description,
                ImageUrl = request.ImageUrl,
                CategoryId = request.CategoryId,
                IsActive = true
            };

            _context.Products.Add(product);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetProduct),
                new { id = product.Id },
                product);
        }

        // PUT: api/products/1
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateProduct(
            int id,
            ProductDto request)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(
                    p => p.Id == id && p.IsActive);

            if (product == null)
            {
                return NotFound(new
                {
                    message = "Product not found."
                });
            }

            var category = await _context.Categories
                .FirstOrDefaultAsync(
                    c => c.Id == request.CategoryId && c.IsActive);

            if (category == null)
            {
                return BadRequest(new
                {
                    message = "The selected category does not exist or is inactive."
                });
            }

            product.Name = request.Name;
            product.Description = request.Description;
            product.ImageUrl = request.ImageUrl;
            product.CategoryId = request.CategoryId;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/products/1
        // Soft delete: product remains in the database.
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(
                    p => p.Id == id && p.IsActive);

            if (product == null)
            {
                return NotFound(new
                {
                    message = "Product not found."
                });
            }

            product.IsActive = false;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Product deactivated successfully."
            });
        }
    }
}
