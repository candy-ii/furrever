using System.Security.Claims;
using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Authorization;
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
    [Authorize]
    [HttpPost]
    public async Task<ActionResult<object>> Create([FromBody] ReplyRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Content))
            return BadRequest("Reply content is required.");

        var thread = await _db.ForumThreads.FindAsync(req.ForumThreadId);
        if (thread is null)
            return NotFound("Thread not found.");

        var user = await CurrentUser();
        if (user is null) return Unauthorized();

        var reply = new Reply
        {
            ForumThreadId = req.ForumThreadId,
            Content = req.Content.Trim(),
            Author = user,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _db.Replies.Add(reply);

        // Notify the thread author when another user replies (FR11).
        if (user.Id != thread.AuthorId)
        {
            _db.Notifications.Add(new Notification
            {
                RecipientId = thread.AuthorId,
                ActorId = user.Id,
                Reply = reply,
                DescriptionIndex = 0,   // "{actor} replied to your thread."
                Link = $"/forum/{thread.Id}"
            });
        }

        await _db.SaveChangesAsync();

        return Ok(new
        {
            reply.Id,
            reply.ForumThreadId,
            reply.Content,
            reply.AuthorId,
            AuthorName = user.FirstName,
            reply.CreatedAt,
            reply.UpdatedAt
        });
    }

    // PUT /api/reply/{id} — edit an existing reply.
    [Authorize]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] ReplyUpdateRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Content))
            return BadRequest("Reply content is required.");

        var reply = await _db.Replies.FindAsync(id);
        if (reply is null) return NotFound();
        if (reply.AuthorId != CurrentUserId())
            return StatusCode(403, "Only the reply's author can change it.");

        reply.Content = req.Content.Trim();
        reply.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE /api/reply/{id} — delete a reply.
    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var reply = await _db.Replies.FindAsync(id);
        if (reply is null) return NotFound();
        if (reply.AuthorId != CurrentUserId())
            return StatusCode(403, "Only the reply's author can delete it.");

        _db.Replies.Remove(reply);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // finds the logged-in user from the id stored in the login cookie, returning null if that account no longer exists
    private async Task<User?> CurrentUser() => await _db.Users.FindAsync(CurrentUserId());

    // reads the user's id from the login cookie
    private int CurrentUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}

public class ReplyRequest
{
    public int ForumThreadId { get; set; }
    public string Content { get; set; } = "";
}

public class ReplyUpdateRequest
{
    public string Content { get; set; } = "";
}
