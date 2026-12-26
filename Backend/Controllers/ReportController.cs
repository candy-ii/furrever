using Backend.Data;
using Backend.Models;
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
    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> GetAll()
    {
        var reports = await _db.Reports
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        var threadIds = reports.Where(r => r.TargetType == "Thread").Select(r => r.TargetId).Distinct().ToList();
        var replyIds = reports.Where(r => r.TargetType == "Reply").Select(r => r.TargetId).Distinct().ToList();

        var threads = await _db.ForumThreads
            .Where(t => threadIds.Contains(t.Id))
            .ToDictionaryAsync(t => t.Id);

        var replies = await _db.Replies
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
                targetAuthor = t.AuthorName;
                targetLink = $"/forum/{t.Id}";
                contentExists = true;
            }
            else if (r.TargetType == "Reply" && replies.TryGetValue(r.TargetId, out var rep))
            {
                targetPreview = rep.Content;
                targetAuthor = rep.AuthorName;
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
                r.ReporterName,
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

    // POST /api/report — report a Thread or Reply and notify the Admin (FR10 & FR11).
    [HttpPost]
    public async Task<ActionResult<Report>> Create([FromBody] ReportRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Reason))
            return BadRequest("Reason is required.");

        var targetType = req.TargetType?.Trim();
        string notificationLink = "/forum";
        string targetSummary;

        if (string.Equals(targetType, "Thread", StringComparison.OrdinalIgnoreCase))
        {
            var thread = await _db.ForumThreads.FindAsync(req.TargetId);
            if (thread is null) return NotFound("Reported thread not found.");
            targetType = "Thread";
            notificationLink = $"/forum/{thread.Id}";
            targetSummary = $"thread \"{thread.Title}\"";
        }
        else if (string.Equals(targetType, "Reply", StringComparison.OrdinalIgnoreCase))
        {
            var reply = await _db.Replies.FindAsync(req.TargetId);
            if (reply is null) return NotFound("Reported reply not found.");
            targetType = "Reply";
            notificationLink = $"/forum/{reply.ForumThreadId}";
            targetSummary = $"reply #{reply.Id} by {reply.AuthorName}";
        }
        else
        {
            return BadRequest("TargetType must be 'Thread' or 'Reply'.");
        }

        var reporter = string.IsNullOrWhiteSpace(req.ReporterName) ? "Anonymous" : req.ReporterName.Trim();

        var report = new Report
        {
            TargetType = targetType,
            TargetId = req.TargetId,
            ReporterName = reporter,
            Reason = req.Reason.Trim(),
            Status = "Pending",
            CreatedAt = DateTime.UtcNow
        };

        _db.Reports.Add(report);

        // Notify Admin whenever a thread or reply is reported.
        _db.Notifications.Add(new Notification
        {
            RecipientName = "Admin",
            Message = $"{reporter} reported {targetSummary}: \"{report.Reason}\"",
            Link = notificationLink,
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        });

        await _db.SaveChangesAsync();

        return Ok(report);
    }

    // PUT /api/report/{id}/dismiss — Admin dismisses a report without deleting content (FR19).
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
}

public class ReportRequest
{
    public string TargetType { get; set; } = "";
    public int TargetId { get; set; }
    public string ReporterName { get; set; } = "";
    public string Reason { get; set; } = "";
}
