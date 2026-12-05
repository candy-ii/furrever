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

    // get /api/listing, which returns every kind of listing with the newest first
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var listings = await _db.Listings.OrderByDescending(l => l.CreatedAt).ToListAsync();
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

    // post /api/listing/adoption, where the logged-in user becomes the owner
    [Authorize]
    [HttpPost("adoption")]
    public async Task<IActionResult> CreateAdoption(AdoptionListingRequest req)
    {
        var userId = CurrentUserId();
        if (!await _db.Users.AnyAsync(u => u.Id == userId))
            return Unauthorized();   // happens if the account was deleted after logging in

        var listing = new AdoptionListing { OwnerId = userId };
        var error = CopyDetails(listing, req);
        if (error != null) return BadRequest(error);

        _db.Listings.Add(listing);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = listing.Id }, ToResponse(listing));
    }

    // put /api/listing/adoption/{id}
    [Authorize]
    [HttpPut("adoption/{id:int}")]
    public async Task<IActionResult> UpdateAdoption(int id, AdoptionListingRequest req)
    {
        var listing = await _db.Listings.OfType<AdoptionListing>().FirstOrDefaultAsync(l => l.Id == id);
        if (listing == null) return NotFound("Listing not found.");
        if (listing.OwnerId != CurrentUserId())
            return StatusCode(403, "Only the listing's owner can change it.");

        var error = CopyDetails(listing, req);
        if (error != null) return BadRequest(error);
        if (req.Status != null) listing.Status = req.Status.Value;   // left out means it stays as it is

        await _db.SaveChangesAsync();
        return Ok(ToResponse(listing));
    }

    // delete /api/listing/{id}, which works for every kind of listing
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

    // copies the pet details shared by every kind of listing from the request onto the listing,
    // returning an error message when something the [Required] checks can't catch is wrong
    private static string? CopyDetails(Listing listing, AdoptionListingRequest req)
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
        listing.Description = req.Description.Trim();
        listing.Diet = req.Diet.Trim();
        listing.PhotoUrls = photoUrls;
        listing.ExtraInfo = EmptyToNull(req.ExtraInfo);
        return null;
    }

    private static string? EmptyToNull(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    // what the frontend gets back, where OwnerId lets it compare with the logged-in user to decide whether
    // to show edit and delete buttons, and the applicants are left out on purpose
    private static object ToResponse(Listing listing) => new
    {
        listing.Id,
        Kind = listing switch { AdoptionListing => "Adoption", _ => "Unknown" },
        listing.OwnerId,
        listing.PetName, listing.Species, listing.OtherSpecies, listing.Breed, listing.Sex,
        listing.AgeGroup, listing.Age, listing.Description, listing.Diet, listing.PhotoUrls,
        listing.ExtraInfo, listing.Status, listing.CreatedAt,
    };
}

// the json the frontend sends, where invalid input gets an automatic 400 error
public record AdoptionListingRequest(
    [Required] string PetName,
    [Required] Species? Species,
    string? OtherSpecies,   // required only when Species is Other, which CopyDetails checks
    string? Breed,
    [Required] Sex? Sex,
    [Required] AgeGroup? AgeGroup,
    string? Age,
    [Required] string Description,
    [Required] string Diet,
    List<string>? PhotoUrls,
    string? ExtraInfo,
    ListingStatus? Status);   // ignored when creating, since a new listing always starts as Active
