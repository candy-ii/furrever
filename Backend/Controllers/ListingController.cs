using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

// anyone, guests included, can browse listings, while creating one needs a login and
// only a listing's owner can edit or delete it
[ApiController]
[Route("api/[controller]")]   // becomes /api/listing
public class ListingController : ControllerBase
{
    private readonly AppDbContext _db;

    public ListingController(AppDbContext db) => _db = db;

    // get /api/listing?skip=0&take=6, which returns one batch of available pets with the newest first, where skip is how many the page already shows,
    // and the rest are optional filters, such as &species=Dog&sex=Male&search=luna, where a listing has to match all that are given
    [HttpGet]
    public async Task<IActionResult> GetAll(
        string? search, Species? species, AgeGroup? ageGroup, Sex? sex, int skip = 0, int take = 6)
    {
        var query = _db.Listings.Where(l => l.Status == ListingStatus.Available);
        if (species != null) query = query.Where(l => l.Species == species);
        if (ageGroup != null) query = query.Where(l => l.AgeGroup == ageGroup);
        if (sex != null) query = query.Where(l => l.Sex == sex);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var text = search.Trim().ToLower();

            // species are stored as numbers, so the text is compared with their names here first, leaving out
            // Other since those listings have their own written species
            var matchingSpecies = Enum.GetValues<Species>()
                .Where(s => s != Species.Other && s.ToString().ToLower().Contains(text))
                .ToList();

            query = query.Where(l =>
                l.PetName.ToLower().Contains(text) ||
                l.Breed!.ToLower().Contains(text) ||
                l.OtherSpecies!.ToLower().Contains(text) ||
                matchingSpecies.Contains(l.Species));
        }

        var listings = await query
            .OrderByDescending(l => l.CreatedAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
        return Ok(listings.Select(ToResponse));
    }

    // get /api/listing/mine, which gives every listing the logged-in user has created, with the newest first
    [Authorize]
    [HttpGet("mine")]
    public async Task<IActionResult> GetMine()
    {
        var userId = CurrentUserId();
        var listings = await _db.Listings
            .Where(l => l.OwnerId == userId)
            .OrderByDescending(l => l.CreatedAt)
            .ToListAsync();
        return Ok(listings.Select(ToResponse));
    }

    // get /api/listing/{id}
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var listing = await _db.Listings.FindAsync(id);
        if (listing == null) return NotFound("Listing not found.");
        return Ok(ToResponse(listing));
    }

    // post /api/listing, where the logged-in user becomes the owner
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(ListingRequest req)
    {
        var userId = CurrentUserId();
        if (!await _db.Users.AnyAsync(u => u.Id == userId))
            return Unauthorized();   // happens if the account was deleted after logging in

        var listing = new Listing { OwnerId = userId };
        var error = CopyDetails(listing, req);
        if (error != null) return BadRequest(error);

        _db.Listings.Add(listing);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = listing.Id }, ToResponse(listing));
    }

    // put /api/listing/{id}
    [Authorize]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ListingRequest req)
    {
        var listing = await _db.Listings.FindAsync(id);
        if (listing == null) return NotFound("Listing not found.");
        if (listing.OwnerId != CurrentUserId())
            return StatusCode(403, "Only the listing's owner can change it.");

        var error = CopyDetails(listing, req);
        if (error != null) return BadRequest(error);

        await _db.SaveChangesAsync();
        return Ok(ToResponse(listing));
    }

    // put /api/listing/{id}/status, which also tells everyone who favourited the pet
    [Authorize]
    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> SetStatus(int id, ListingStatusRequest req)
    {
        var listing = await _db.Listings.FindAsync(id);
        if (listing == null) return NotFound("Listing not found.");
        if (listing.OwnerId != CurrentUserId())
            return StatusCode(403, "Only the listing's owner can change its status.");
        if (listing.Status == req.Status) return NoContent();   // so that it only notifies about real changes

        listing.Status = req.Status!.Value;

        // the notifications about the previous status aren't true anymore
        _db.Notifications.RemoveRange(_db.Notifications.Where(n => n.ListingId == id));

        // the number is the position of the text in Notification.Descriptions
        var userIds = await _db.Favourites.Where(f => f.ListingId == id).Select(f => f.UserId).ToListAsync();
        foreach (var userId in userIds)
            _db.Notifications.Add(new Notification
            {
                RecipientId = userId,
                ActorId = listing.OwnerId,
                ListingId = id,
                DescriptionIndex = listing.Status == ListingStatus.Available ? 7 : 8,
                Link = $"/listings/{id}",
            });

        await _db.SaveChangesAsync();
        return NoContent();
    }

    // delete /api/listing/{id}
    [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var listing = await _db.Listings.FindAsync(id);
        if (listing == null) return NotFound("Listing not found.");
        if (listing.OwnerId != CurrentUserId())
            return StatusCode(403, "Only the listing's owner can delete it.");

        _db.Listings.Remove(listing);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // reads the user's id from the login cookie, or returns 0 for guests, which never matches a real id
    private int CurrentUserId() =>
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

    // copies the pet details from the request onto the listing, which both creating and editing use,
    // returning an error message when something the [Required] checks can't catch is wrong
    private static string? CopyDetails(Listing listing, ListingRequest req)
    {
        if (req.Species == Species.Other && string.IsNullOrWhiteSpace(req.OtherSpecies))
            return "Please write the species when choosing Other.";

        var photoUrls = (req.PhotoUrls ?? new())
            .Where(url => !string.IsNullOrWhiteSpace(url))
            .Select(url => url.Trim())
            .ToList();
        if (photoUrls.Count == 0) return "At least one photo is required.";

        listing.PetName = req.PetName.Trim();
        listing.Species = req.Species!.Value;
        listing.OtherSpecies = req.Species == Species.Other ? req.OtherSpecies!.Trim() : null;
        listing.Breed = EmptyToNull(req.Breed);
        listing.Sex = req.Sex!.Value;
        listing.AgeGroup = req.AgeGroup!.Value;
        listing.Age = EmptyToNull(req.Age);
        listing.Description = req.Description?.Trim() ?? "";
        listing.Diet = req.Diet.Trim();
        listing.PhotoUrls = photoUrls;
        listing.ExtraInfo = EmptyToNull(req.ExtraInfo);
        return null;
    }

    private static string? EmptyToNull(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    // what the frontend gets back, where OwnerId lets it compare with the logged-in user to decide whether
    // to show edit and delete buttons, and the applicants are left out on purpose, while FavouriteController uses it too,
    // which is why it isn't private
    internal static object ToResponse(Listing listing) => new
    {
        listing.Id,
        listing.OwnerId,
        listing.PetName, listing.Species, listing.OtherSpecies, listing.Breed, listing.Sex,
        listing.AgeGroup, listing.Age, listing.Description, listing.Diet, listing.PhotoUrls,
        listing.ExtraInfo, listing.Status, listing.CreatedAt,
    };
}

// the json the frontend sends, where invalid input gets an automatic 400 error
public record ListingRequest(
    [Required] string PetName,
    [Required] Species? Species,
    string? OtherSpecies,   // required only when Species is Other, which CopyDetails checks
    string? Breed,
    [Required] Sex? Sex,
    [Required] AgeGroup? AgeGroup,
    string? Age,
    string? Description,
    [Required] string Diet,
    List<string>? PhotoUrls,
    string? ExtraInfo);

public record ListingStatusRequest([Required] ListingStatus? Status);   // "Available" or "Adopted"
