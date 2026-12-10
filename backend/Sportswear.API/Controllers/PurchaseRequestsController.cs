
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sportswear.API.Data;
using Sportswear.API.DTOs;
using Sportswear.API.Models;

namespace Sportswear.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseRequestsController : ControllerBase
    {
        private readonly SportswearDbContext _context;

        public PurchaseRequestsController(SportswearDbContext context)
        {
            _context = context;
        }

        // POST: api/purchaserequests
        [HttpPost]
        public async Task<IActionResult> CreatePurchaseRequest(
            CreatePurchaseRequestDto request)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(p =>
                    p.Id == request.ProductId && p.IsActive);

            if (product == null)
            {
                return BadRequest(new
                {
                    message = "The selected product does not exist or is unavailable."
                });
            }

            var purchaseRequest = new PurchaseRequest
            {
                CustomerName = request.CustomerName,
                Email = request.Email,
                Phone = request.Phone,
                Organization = request.Organization,
                ProductId = request.ProductId,
                Quantity = request.Quantity,
                PreferredSize = request.PreferredSize,
                AdditionalRequirements = request.AdditionalRequirements,
                Status = "Pending",
                CreatedAtUtc = DateTime.UtcNow
            };

            _context.PurchaseRequests.Add(purchaseRequest);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetPurchaseRequest),
                new { id = purchaseRequest.Id },
                new
                {
                    message = "Purchase request submitted successfully.",
                    purchaseRequest.Id,
                    purchaseRequest.Status
                });
        }

        // GET: api/purchaserequests
        [HttpGet]
        public async Task<IActionResult> GetAllPurchaseRequests()
        {
            var requests = await _context.PurchaseRequests
                .Include(p => p.Product)
                .OrderByDescending(p => p.CreatedAtUtc)
                .ToListAsync();

            return Ok(requests);
        }

        // GET: api/purchaserequests/1
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetPurchaseRequest(int id)
        {
            var request = await _context.PurchaseRequests
                .Include(p => p.Product)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (request == null)
            {
                return NotFound(new
                {
                    message = "Purchase request not found."
                });
            }

            return Ok(request);
        }
    }
}
