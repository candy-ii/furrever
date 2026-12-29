using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

// Provides site-wide statistics and pending moderation/approval items for Admins (FR20).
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

        // all of them rather than the first few, since the dashboard is the only place to approve them, with the one that has
        // waited the longest first, and without the ones that their creator closed in the meantime
        var pendingFundraisers = await _db.Fundraisers
            .Where(f => f.Status == FundraiserStatus.Pending && f.IsOpen)
            .OrderBy(f => f.CreatedAt)
            .Select(f => new PendingFundraiserItem
            {
                Id = f.Id,
                Title = f.PetName,
                CreatorName = f.CreatorFirstName,
                GoalAmount = f.GoalAmount,
                CreatedAt = f.CreatedAt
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
            TotalApplications = await _db.Applications.CountAsync(),
            TotalDonationsAmount = await _db.Donations.SumAsync(d => d.Amount),
            PendingFundraisersCount = pendingFundraisers.Count,
            PendingFundraisers = pendingFundraisers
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
