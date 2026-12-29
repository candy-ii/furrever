using Backend.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

// Provides site-wide statistics and pending moderation/approval items for Admins (FR20).
// Skeleton fields for Application, Donation, and Fundraiser are clearly marked so teammates
// can wire them in as soon as FR7 and FR17 are implemented.
[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/[controller]")]   // -> /api/admindashboard
public class AdminDashboardController : ControllerBase
{
    private readonly AppDbContext _db;

    public AdminDashboardController(AppDbContext db) => _db = db;

    // GET /api/admindashboard
    [HttpGet]
    public async Task<ActionResult<AdminDashboardResponse>> GetSummary()
    {
        var pendingReports = await _db.Reports
            .Where(r => r.Status == "Pending")
            .OrderByDescending(r => r.CreatedAt)
            .Take(5)
            .Select(r => new PendingReportItem
            {
                Id = r.Id,
                TargetType = r.TargetType,
                TargetId = r.TargetId,
                ReporterName = r.Reporter.FirstName,
                Reason = r.Reason,
                CreatedAt = r.CreatedAt
            })
            .ToListAsync();

        var response = new AdminDashboardResponse
        {
            // ── Live database counts ──────────────────────────────────────────
            TotalUsers = await _db.Users.CountAsync(),
            TotalListings = await _db.Listings.CountAsync(),
            TotalBlogPosts = await _db.BlogPosts.CountAsync(),
            TotalForumThreads = await _db.ForumThreads.CountAsync(),
            TotalReplies = await _db.Replies.CountAsync(),
            OpenReportsCount = await _db.Reports.CountAsync(r => r.Status == "Pending"),
            PendingReports = pendingReports,

            // ── Partner / Team feature placeholders (wire up once built) ──────
            // TODO (FR7): replace with `await _db.Applications.CountAsync()`
            TotalApplications = 0,
            // TODO (FR16/FR17): replace with `await _db.Donations.SumAsync(d => d.Amount)`
            TotalDonationsAmount = 0m,
            // TODO (FR17): replace with `await _db.Fundraisers.CountAsync(f => f.Status == "Pending")`
            PendingFundraisersCount = 0,
            // TODO (FR17): populate from `_db.Fundraisers.Where(f => f.Status == "Pending")`
            PendingFundraisers = new List<PendingFundraiserItem>()
        };

        return Ok(response);
    }
}

public class AdminDashboardResponse
{
    public int TotalUsers { get; set; }
    public int TotalListings { get; set; }
    public int TotalBlogPosts { get; set; }
    public int TotalForumThreads { get; set; }
    public int TotalReplies { get; set; }
    public int OpenReportsCount { get; set; }

    // Partner placeholders (FR7, FR16, FR17)
    public int TotalApplications { get; set; }
    public decimal TotalDonationsAmount { get; set; }
    public int PendingFundraisersCount { get; set; }

    public List<PendingReportItem> PendingReports { get; set; } = new();
    public List<PendingFundraiserItem> PendingFundraisers { get; set; } = new();
}

public class PendingReportItem
{
    public int Id { get; set; }
    public string TargetType { get; set; } = "";
    public int TargetId { get; set; }
    public string ReporterName { get; set; } = "";
    public string Reason { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}

public class PendingFundraiserItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string CreatorName { get; set; } = "";
    public decimal GoalAmount { get; set; }
    public DateTime CreatedAt { get; set; }
}
