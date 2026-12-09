
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportswear.API.Data;
using Sportswear.API.Models;

namespace Sportswear.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly SportswearDbContext _context;

        public CategoriesController(SportswearDbContext context)
        {
            _context = context;
        }

        // GET: api/categories
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Category>>> GetCategories()
        {
            var categories = await _context.Categories
                .Where(c => c.IsActive)
                .ToListAsync();

            return Ok(categories);
        }
    }
}
