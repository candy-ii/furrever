using System.Security.Claims;
using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]   // -> /api/thread
public class ThreadController : ControllerBase
{
    private readonly AppDbContext _db;

    public ThreadController(AppDbContext db) => _db = db;

    // GET /api/thread — list all forum threads, newest first, with reply counts.
    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> GetAll()
    {
        var threads = await _db.ForumThreads
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new
            {
                t.Id,
                t.Title,
                Excerpt = t.Content.Length > 180
                    ? t.Content.Substring(0, 180) + "…"
                    : t.Content,
                t.AuthorId,
                AuthorName = t.Author.FirstName,
                t.Category,
                t.CreatedAt,
                t.UpdatedAt,
                ReplyCount = t.Replies.Count
            })
            .ToListAsync();

        return Ok(threads);
    }

    // GET /api/thread/{id} — single thread with all its replies.
    [HttpGet("{id}")]
    public async Task<ActionResult<object>> GetById(int id)
    {
        var thread = await _db.ForumThreads
            .Include(t => t.Author)
            .Include(t => t.Replies.OrderBy(r => r.CreatedAt))
            .ThenInclude(r => r.Author)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (thread is null) return NotFound("Thread not found.");

        return Ok(new
        {
            thread.Id,
            thread.Title,
            thread.Content,
            thread.AuthorId,
            AuthorName = thread.Author.FirstName,
            thread.Category,
            thread.CreatedAt,
            thread.UpdatedAt,
            Replies = thread.Replies.Select(r => new
            {
                r.Id,
                r.ForumThreadId,
                r.Content,
                r.AuthorId,
                AuthorName = r.Author.FirstName,
                r.CreatedAt,
                r.UpdatedAt
            })
        });
    }

    // POST /api/thread — create a new forum thread.
    [Authorize]
    [HttpPost]
    public async Task<ActionResult<object>> Create([FromBody] ThreadRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Title) || string.IsNullOrWhiteSpace(req.Content))
            return BadRequest("Title and content are required.");

        var user = await CurrentUser();
        if (user is null) return Unauthorized();

        var thread = new ForumThread
        {
            Title = req.Title.Trim(),
            Content = req.Content.Trim(),
            Author = user,
            Category = string.IsNullOrWhiteSpace(req.Category) ? "General" : req.Category.Trim(),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _db.ForumThreads.Add(thread);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = thread.Id }, new
        {
            thread.Id,
            thread.Title,
            thread.Content,
            thread.AuthorId,
            AuthorName = thread.Author.FirstName,
            thread.Category,
            thread.CreatedAt,
            thread.UpdatedAt
        });
    }

    // PUT /api/thread/{id} — edit an existing forum thread.
    [Authorize]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] ThreadRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Title) || string.IsNullOrWhiteSpace(req.Content))
            return BadRequest("Title and content are required.");

        var thread = await _db.ForumThreads.FindAsync(id);
        if (thread is null) return NotFound();
        if (thread.AuthorId != CurrentUserId())
            return StatusCode(403, "Only the thread's author can change it.");

        thread.Title = req.Title.Trim();
        thread.Content = req.Content.Trim();
        if (!string.IsNullOrWhiteSpace(req.Category))
            thread.Category = req.Category.Trim();
        thread.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE /api/thread/{id} — delete a forum thread and its replies.
    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var thread = await _db.ForumThreads
            .Include(t => t.Replies)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (thread is null) return NotFound();
        if (thread.AuthorId != CurrentUserId())
            return StatusCode(403, "Only the thread's author can delete it.");

        _db.ForumThreads.Remove(thread);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // finds the logged-in user from the id stored in the login cookie, returning null if that account no longer exists
    private async Task<User?> CurrentUser() => await _db.Users.FindAsync(CurrentUserId());

    // reads the user's id from the login cookie
    private int CurrentUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}

public class ThreadRequest
{
    public string Title { get; set; } = "";
    public string Content { get; set; } = "";
    public string Category { get; set; } = "General";
}
