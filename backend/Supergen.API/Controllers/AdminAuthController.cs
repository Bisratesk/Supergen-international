
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Supergen.API.Data;
using Supergen.API.Models.DTOs;
using Supergen.API.Services;
using Microsoft.AspNetCore.Authorization;
using Supergen.API.Models;

namespace Supergen.API.Controllers
{
    [ApiController]
    [Route("api/admin")]
    public class AdminAuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly AdminAuthService _authService;

        public AdminAuthController(
            ApplicationDbContext context,
            AdminAuthService authService)
        {
            _context = context;
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] AdminLoginRequest request)
        {
            var admin = await _context.Admins
                .FirstOrDefaultAsync(a => a.Email == request.Email);

            if (admin == null ||
                !_authService.VerifyPassword(admin, request.Password))
            {
                return Unauthorized(new
                {
                    message = "Invalid email or password."
                });
            }

            var token = _authService.GenerateToken(admin);

            return Ok(new
            {
                message = "Login successful.",
                token,
                admin = new
                {
                    admin.Id,
                    admin.FullName,
                    admin.Email
                }
            });
        }

[Authorize]
[HttpGet("dashboard")]
public async Task<IActionResult> GetDashboard()
{
    var dashboard = new AdminDashboardDto
    {
        TotalApplications = await _context.Applications.CountAsync(),

        PendingApplications = await _context.Applications
            .CountAsync(a => a.Status == "Pending"),

        ApprovedApplications = await _context.Applications
            .CountAsync(a => a.Status == "Approved"),

        RejectedApplications = await _context.Applications
            .CountAsync(a => a.Status == "Rejected"),

        TotalCandidates = await _context.Candidates.CountAsync(),

        TotalScholarships = await _context.Scholarships.CountAsync(),

        RecentApplications = await _context.Applications
            .OrderByDescending(a => a.SubmittedAt)
            .Take(5)
            .Select(a => new RecentApplicationDto
            {
                ApplicationId = a.Id,
                CandidateName = a.Candidate!.FullName,
                ScholarshipTitle = a.Scholarship!.Title,
                Status = a.Status,
                SubmittedAt = a.SubmittedAt
            })
            .ToListAsync()
    };

    return Ok(dashboard);
}

    }
}
