
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Supergen.API.Data;

namespace Supergen.API.Controllers
{
    [ApiController]
    [Route("api/admin/dashboard")]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("stats")]
        public async Task<IActionResult> GetStats()
        {
            var totalScholarships = await _context.Scholarships.CountAsync();

            var openScholarships = await _context.Scholarships
                .CountAsync(s => s.IsOpen);

            var closedScholarships = await _context.Scholarships
                .CountAsync(s => !s.IsOpen);

            var totalCandidates = await _context.Candidates.CountAsync();

            var totalApplications = await _context.Applications.CountAsync();

            var pendingApplications = await _context.Applications
                .CountAsync(a => a.Status == "Pending");

            var approvedApplications = await _context.Applications
                .CountAsync(a => a.Status == "Approved");

            var rejectedApplications = await _context.Applications
                .CountAsync(a => a.Status == "Rejected");

            return Ok(new
            {
                totalScholarships,
                openScholarships,
                closedScholarships,
                totalCandidates,
                totalApplications,
                pendingApplications,
                approvedApplications,
                rejectedApplications
            });
        }
    }
}
