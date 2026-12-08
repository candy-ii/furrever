using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]   // -> /api/reply
public class ReplyController : ControllerBase
{
    private readonly AppDbContext _db;

    public ReplyController(AppDbContext db) => _db = db;

    // POST /api/reply — add a reply to a thread and notify the thread author.
    [HttpPost]
    public async Task<ActionResult<object>> Create([FromBody] ReplyRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Content))
            return BadRequest("Reply content is required.");

        var thread = await _db.ForumThreads.FindAsync(req.ForumThreadId);
        if (thread is null)
            return NotFound("Thread not found.");

        var authorName = string.IsNullOrWhiteSpace(req.AuthorName) ? "Anonymous" : req.AuthorName.Trim();

        var reply = new Reply
        {
            ForumThreadId = req.ForumThreadId,
            Content = req.Content.Trim(),
            AuthorName = authorName,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _db.Replies.Add(reply);

        // Notify the thread author when another user replies (FR11).
        if (!string.Equals(authorName, thread.AuthorName, StringComparison.OrdinalIgnoreCase))
        {
            _db.Notifications.Add(new Notification
            {
                RecipientName = thread.AuthorName,
                Message = $"{authorName} replied to your thread \"{thread.Title}\"",
                Link = $"/forum/{thread.Id}",
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            });
        }

        await _db.SaveChangesAsync();

        return Ok(new
        {
            reply.Id,
            reply.ForumThreadId,
            reply.Content,
            reply.AuthorName,
            reply.CreatedAt,
            reply.UpdatedAt
        });
    }

    // PUT /api/reply/{id} — edit an existing reply.
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] ReplyUpdateRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Content))
            return BadRequest("Reply content is required.");

        var reply = await _db.Replies.FindAsync(id);
        if (reply is null) return NotFound();

        reply.Content = req.Content.Trim();
        reply.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE /api/reply/{id} — delete a reply.
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var reply = await _db.Replies.FindAsync(id);
        if (reply is null) return NotFound();

        _db.Replies.Remove(reply);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}

public class ReplyRequest
{
    public int ForumThreadId { get; set; }
    public string Content { get; set; } = "";
    public string AuthorName { get; set; } = "";
}

public class ReplyUpdateRequest
{
    public string Content { get; set; } = "";
}
