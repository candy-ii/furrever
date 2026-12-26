using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

// FR5: anyone, guests included, can browse the posts, while creating one needs a login and only its creator can change its
// status or delete it
[ApiController]
[Route("api/[controller]")]   // becomes /api/lostfound
public class LostFoundController : ControllerBase
{
    private readonly AppDbContext _db;

    public LostFoundController(AppDbContext db) => _db = db;

    // get /api/lostfound?search=dhaka&skip=0&take=6, which returns one batch with the newest first, where skip is how many
    // the page already shows, and where every word of the search has to be in the city, state or country
    [HttpGet]
    public async Task<IActionResult> GetAll(string? search, int skip = 0, int take = 6)
    {
        IQueryable<LostFoundPost> query = _db.LostFoundPosts;
        foreach (var word in (search ?? "").ToLower().Split([' ', ','], StringSplitOptions.RemoveEmptyEntries))
            query = query.Where(p =>
                p.City.ToLower().Contains(word) || p.State.ToLower().Contains(word) || p.Country.ToLower().Contains(word));

        var posts = await query.OrderByDescending(p => p.CreatedAt).Skip(skip).Take(take).ToListAsync();
        return Ok(posts.Select(ToResponse));
    }

    // get /api/lostfound/mine, which gives every post the logged-in user has created, with the newest first
    [Authorize]
    [HttpGet("mine")]
    public async Task<IActionResult> GetMine()
    {
        var userId = CurrentUserId();
        var posts = await _db.LostFoundPosts
            .Where(p => p.CreatorId == userId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
        return Ok(posts.Select(ToResponse));
    }

    // post /api/lostfound, where the logged-in user becomes the creator, and which notifies the users in the same area
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(LostFoundRequest req)
    {
        var userId = CurrentUserId();
        if (!await _db.Users.AnyAsync(u => u.Id == userId))
            return Unauthorized();   // happens if the account was deleted after logging in

        var photoUrls = (req.PhotoUrls ?? new())
            .Where(url => !string.IsNullOrWhiteSpace(url))
            .Select(url => url.Trim())
            .ToList();
        if (photoUrls.Count == 0) return BadRequest("At least one photo is required.");

        // allows one day extra, since it can already be tomorrow where the user lives
        if (req.LastSeen > DateOnly.FromDateTime(DateTime.UtcNow).AddDays(1))
            return BadRequest("The last seen date can't be in the future.");

        var post = new LostFoundPost
        {
            CreatorId = userId,
            PetName = req.PetName.Trim(),
            Description = req.Description.Trim(),
            PhotoUrls = photoUrls,
            City = req.City.Trim(),
            State = req.State.Trim(),
            Country = req.Country.Trim(),
            LastSeen = req.LastSeen!.Value,
        };
        _db.LostFoundPosts.Add(post);
        await NotifyArea(post);
        await _db.SaveChangesAsync();
        return Ok(ToResponse(post));
    }

    // put /api/lostfound/{id}/status, which notifies the users in the same area again
    [Authorize]
    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> SetStatus(int id, LostFoundStatusRequest req)
    {
        var post = await _db.LostFoundPosts.FindAsync(id);
        if (post == null) return NotFound("Post not found.");
        if (post.CreatorId != CurrentUserId())
            return StatusCode(403, "Only the post's creator can change its status.");
        if (post.Status == req.Status) return NoContent();   // so that it only notifies about real changes

        post.Status = req.Status!.Value;

        // the notifications about the previous status aren't true anymore
        _db.Notifications.RemoveRange(_db.Notifications.Where(n => n.LostFoundPostId == id));
        await NotifyArea(post);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // delete /api/lostfound/{id}, which deletes its notifications too
    [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var post = await _db.LostFoundPosts.FindAsync(id);
        if (post == null) return NotFound("Post not found.");
        if (post.CreatorId != CurrentUserId())
            return StatusCode(403, "Only the post's creator can delete it.");

        _db.LostFoundPosts.Remove(post);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // prepares a notification about the post's status for every other user whose profile has the same city, state and
    // country, ignoring capitals, which are saved together with the post
    private async Task NotifyArea(LostFoundPost post)
    {
        var (city, state, country) = (post.City.ToLower(), post.State.ToLower(), post.Country.ToLower());
        var userIds = await _db.Users
            .Where(u => u.Id != post.CreatorId &&
                u.City.ToLower() == city && u.State.ToLower() == state && u.Country.ToLower() == country)
            .Select(u => u.Id)
            .ToListAsync();

        // the number is the position of the text in Notification.Descriptions
        foreach (var userId in userIds)
            _db.Notifications.Add(new Notification
            {
                RecipientId = userId,
                ActorId = post.CreatorId,
                LostFoundPost = post,
                DescriptionIndex = post.Status == LostFoundStatus.Missing ? 10 : 11,
                Link = "/lost-found",
            });
    }

    // reads the user's id from the login cookie
    private int CurrentUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // what the frontend gets back, where CreatorId is for the contact button
    private static object ToResponse(LostFoundPost post) => new
    {
        post.Id, post.CreatorId, post.PetName, post.Description, post.PhotoUrls,
        post.City, post.State, post.Country, post.LastSeen, post.Status, post.CreatedAt,
    };
}

// the json the frontend sends, where invalid input gets an automatic 400 error
public record LostFoundRequest(
    [Required] string PetName,
    [Required] string Description,
    [Required] string City,
    [Required] string State,
    [Required] string Country,
    [Required] DateOnly? LastSeen,
    List<string>? PhotoUrls);

public record LostFoundStatusRequest([Required] LostFoundStatus? Status);   // "Missing" or "Found"
