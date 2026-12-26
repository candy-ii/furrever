using System.Globalization;
using System.Security.Claims;
using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

// every endpoint here needs a login and only ever works on the logged-in user's own notifications
[ApiController]
[Authorize]
[Route("api/[controller]")]   // becomes /api/notification
public class NotificationController : ControllerBase
{
    private readonly AppDbContext _db;

    public NotificationController(AppDbContext db) => _db = db;

    // get /api/notification, with the newest first
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var userId = CurrentUserId();
        var notifications = await _db.Notifications
            .Include(n => n.Actor)
            .Include(n => n.Application!.Listing)
            .Include(n => n.Donation!.Fundraiser)
            .Include(n => n.Listing)
            .Include(n => n.Favourite!.Listing)
            .Include(n => n.LostFoundPost)
            .Where(n => n.RecipientId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();

        return Ok(notifications.Select(n => new
        {
            n.Id,
            n.ActorId,
            ActorPictureUrl = n.Actor?.ProfilePictureUrl,
            Description = Notification.Descriptions[n.DescriptionIndex]
                .Replace("{actor}", n.Actor?.FirstName ?? "Someone")
                .Replace("{pet}", n.Application?.Listing.PetName ?? n.Donation?.Fundraiser.PetName ??
                    n.Listing?.PetName ?? n.Favourite?.Listing.PetName ?? n.LostFoundPost?.PetName)
                .Replace("{city}", n.LostFoundPost?.City)
                .Replace("{donor}", n.Donation?.DonorFirstName)
                .Replace("{amount}", n.Donation?.Amount.ToString("$0.00", CultureInfo.InvariantCulture)),
            n.Link,
            n.CreatedAt,
            n.IsRead,
        }));
    }

    // put /api/notification/{id}/read
    [HttpPut("{id:int}/read")]
    public async Task<IActionResult> MarkAsRead(int id)
    {
        var userId = CurrentUserId();
        var notification = await _db.Notifications.FirstOrDefaultAsync(n => n.Id == id && n.RecipientId == userId);
        if (notification == null) return NotFound("Notification not found.");

        notification.IsRead = true;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // put /api/notification/read-all
    [HttpPut("read-all")]
    public async Task<IActionResult> MarkAllAsRead()
    {
        var userId = CurrentUserId();
        var unread = await _db.Notifications.Where(n => n.RecipientId == userId && !n.IsRead).ToListAsync();
        foreach (var n in unread) n.IsRead = true;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    // reads the user's id from the login cookie
    private int CurrentUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
