using System.Security.Claims;
using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

// FR4: every endpoint here needs a login and only ever works on the logged-in user's own favourites
[ApiController]
[Authorize]
[Route("api/[controller]")]   // becomes /api/favourite
public class FavouriteController : ControllerBase
{
    private readonly AppDbContext _db;

    public FavouriteController(AppDbContext db) => _db = db;

    // get /api/favourite, which gives the favourited listings themselves, adopted ones included, with the latest favourite first
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var userId = CurrentUserId();
        var listings = await _db.Favourites
            .Where(f => f.UserId == userId)
            .OrderByDescending(f => f.CreatedAt)
            .Select(f => f.Listing)
            .ToListAsync();
        return Ok(listings.Select(ListingController.ToResponse));
    }

    // put /api/favourite/{listingId}, where favouriting the same pet again changes nothing
    [HttpPut("{listingId:int}")]
    public async Task<IActionResult> Add(int listingId)
    {
        var userId = CurrentUserId();
        var listing = await _db.Listings.FindAsync(listingId);
        if (listing == null) return NotFound("Listing not found.");
        if (listing.OwnerId == userId) return BadRequest("You can't favourite your own pet.");
        if (await _db.Favourites.AnyAsync(f => f.UserId == userId && f.ListingId == listingId)) return NoContent();

        var favourite = new Favourite { UserId = userId, ListingId = listingId };
        _db.Favourites.Add(favourite);

        // tells the owner about it, and removing the favourite deletes this notification too
        _db.Notifications.Add(new Notification
        {
            RecipientId = listing.OwnerId,
            ActorId = userId,
            Favourite = favourite,
            DescriptionIndex = 9,   // "{actor} liked {pet}!"
            Link = $"/listings/{listingId}",
        });
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // delete /api/favourite/{listingId}, where removing one that isn't there changes nothing
    [HttpDelete("{listingId:int}")]
    public async Task<IActionResult> Remove(int listingId)
    {
        var userId = CurrentUserId();
        _db.Favourites.RemoveRange(_db.Favourites.Where(f => f.UserId == userId && f.ListingId == listingId));
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // reads the user's id from the login cookie
    private int CurrentUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
