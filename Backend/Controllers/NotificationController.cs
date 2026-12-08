using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]   // -> /api/notification
public class NotificationController : ControllerBase
{
    private readonly AppDbContext _db;

    public NotificationController(AppDbContext db) => _db = db;

    // GET /api/notification?recipient=Afnan — fetch notifications for a user (or all if omitted).
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Notification>>> Get([FromQuery] string? recipient)
    {
        var query = _db.Notifications.AsQueryable();

        if (!string.IsNullOrWhiteSpace(recipient))
        {
            var r = recipient.Trim().ToLower();
            query = query.Where(n => n.RecipientName.ToLower() == r);
        }

        return await query
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();
    }

    // PUT /api/notification/{id}/read — mark a single notification as read.
    [HttpPut("{id}/read")]
    public async Task<IActionResult> MarkAsRead(int id)
    {
        var notification = await _db.Notifications.FindAsync(id);
        if (notification is null) return NotFound();

        notification.IsRead = true;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // PUT /api/notification/read-all?recipient=Afnan — mark all notifications as read.
    [HttpPut("read-all")]
    public async Task<IActionResult> MarkAllAsRead([FromQuery] string? recipient)
    {
        var query = _db.Notifications.Where(n => !n.IsRead);

        if (!string.IsNullOrWhiteSpace(recipient))
        {
            var r = recipient.Trim().ToLower();
            query = query.Where(n => n.RecipientName.ToLower() == r);
        }

        var unread = await query.ToListAsync();
        foreach (var n in unread)
            n.IsRead = true;

        await _db.SaveChangesAsync();
        return NoContent();
    }
}
