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

    // GET /api/report — list all reports, newest first.
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Report>>> GetAll() =>
        await _db.Reports
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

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
}

public class ReportRequest
{
    public string TargetType { get; set; } = "";
    public int TargetId { get; set; }
    public string ReporterName { get; set; } = "";
    public string Reason { get; set; } = "";
}
