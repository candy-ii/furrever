using System.Security.Claims;
using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]   // -> /api/report
public class ReportController : ControllerBase
{
    private readonly AppDbContext _db;

    public ReportController(AppDbContext db) => _db = db;

    // GET /api/report — list all reports with a preview of the reported content (FR19).
    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> GetAll()
    {
        var reports = await _db.Reports
            .Include(r => r.Reporter)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        var threadIds = reports.Where(r => r.TargetType == "Thread").Select(r => r.TargetId).Distinct().ToList();
        var replyIds = reports.Where(r => r.TargetType == "Reply").Select(r => r.TargetId).Distinct().ToList();

        var threads = await _db.ForumThreads
            .Include(t => t.Author)
            .Where(t => threadIds.Contains(t.Id))
            .ToDictionaryAsync(t => t.Id);

        var replies = await _db.Replies
            .Include(r => r.Author)
            .Where(r => replyIds.Contains(r.Id))
            .ToDictionaryAsync(r => r.Id);

        var result = reports.Select(r =>
        {
            string targetPreview = "(Deleted content)";
            string targetAuthor = "";
            string targetLink = "/forum";
            bool contentExists = false;

            if (r.TargetType == "Thread" && threads.TryGetValue(r.TargetId, out var t))
            {
                targetPreview = $"{t.Title} — {t.Content}";
                targetAuthor = t.Author.FirstName;
                targetLink = $"/forum/{t.Id}";
                contentExists = true;
            }
            else if (r.TargetType == "Reply" && replies.TryGetValue(r.TargetId, out var rep))
            {
                targetPreview = rep.Content;
                targetAuthor = rep.Author.FirstName;
                targetLink = $"/forum/{rep.ForumThreadId}";
                contentExists = true;
            }

            if (targetPreview.Length > 160)
                targetPreview = targetPreview.Substring(0, 160) + "…";

            return new
            {
                r.Id,
                r.TargetType,
                r.TargetId,
                ReporterName = r.Reporter.FirstName,
                r.Reason,
                r.Status,
                r.CreatedAt,
                TargetPreview = targetPreview,
                TargetAuthor = targetAuthor,
                TargetLink = targetLink,
                ContentExists = contentExists
            };
        });

        return Ok(result);
    }

    // POST /api/report — report a Thread or Reply, which then shows in the moderation queue (FR10 & FR11).
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ReportRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Reason))
            return BadRequest("Reason is required.");

        var targetType = req.TargetType?.Trim();

        if (string.Equals(targetType, "Thread", StringComparison.OrdinalIgnoreCase))
        {
            var thread = await _db.ForumThreads.FindAsync(req.TargetId);
            if (thread is null) return NotFound("Reported thread not found.");
            targetType = "Thread";
        }
        else if (string.Equals(targetType, "Reply", StringComparison.OrdinalIgnoreCase))
        {
            var reply = await _db.Replies.FindAsync(req.TargetId);
            if (reply is null) return NotFound("Reported reply not found.");
            targetType = "Reply";
        }
        else
        {
            return BadRequest("TargetType must be 'Thread' or 'Reply'.");
        }

        var user = await CurrentUser();
        if (user is null) return Unauthorized();

        var report = new Report
        {
            TargetType = targetType,
            TargetId = req.TargetId,
            Reporter = user,
            Reason = req.Reason.Trim(),
            Status = "Pending",
            CreatedAt = DateTime.UtcNow
        };

        _db.Reports.Add(report);

        await _db.SaveChangesAsync();

        // picks the fields by hand, since sending the whole report would send its reporter's account details too
        return Ok(new
        {
            report.Id, report.TargetType, report.TargetId, ReporterName = user.FirstName,
            report.Reason, report.Status, report.CreatedAt
        });
    }

    // PUT /api/report/{id}/dismiss — Admin dismisses a report without deleting content (FR19).
    [Authorize(Roles = "Admin")]
    [HttpPut("{id}/dismiss")]
    public async Task<IActionResult> Dismiss(int id)
    {
        var report = await _db.Reports.FindAsync(id);
        if (report is null) return NotFound();

        report.Status = "Dismissed";
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE /api/report/{id}/content — Admin deletes the reported thread/reply and resolves reports (FR19).
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}/content")]
    public async Task<IActionResult> DeleteReportedContent(int id)
    {
        var report = await _db.Reports.FindAsync(id);
        if (report is null) return NotFound();

        if (report.TargetType == "Thread")
        {
            var thread = await _db.ForumThreads
                .Include(t => t.Replies)
                .FirstOrDefaultAsync(t => t.Id == report.TargetId);
            if (thread is not null)
                _db.ForumThreads.Remove(thread);
        }
        else if (report.TargetType == "Reply")
        {
            var reply = await _db.Replies.FindAsync(report.TargetId);
            if (reply is not null)
                _db.Replies.Remove(reply);
        }

        // Mark this report (and any other pending reports for the same target) as Resolved.
        var relatedReports = await _db.Reports
            .Where(r => r.TargetType == report.TargetType && r.TargetId == report.TargetId && r.Status == "Pending")
            .ToListAsync();

        foreach (var r in relatedReports)
            r.Status = "Resolved";

        report.Status = "Resolved";
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // finds the logged-in user from the id stored in the login cookie, returning null if that account no longer exists
    private async Task<User?> CurrentUser() =>
        await _db.Users.FindAsync(int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!));
}

public class ReportRequest
{
    public string TargetType { get; set; } = "";
    public int TargetId { get; set; }
    public string Reason { get; set; } = "";
}
