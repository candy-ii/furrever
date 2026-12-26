using System.Security.Claims;
using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

// FR7: users apply for pets and can revoke their applications, while the pet's owner reviews and approves or rejects them
[ApiController]
[Authorize]
[Route("api/[controller]")]   // becomes /api/application
public class ApplicationController : ControllerBase
{
    private readonly AppDbContext _db;

    public ApplicationController(AppDbContext db) => _db = db;

    // post /api/application, where the applicant comes from the login and the owner comes from the listing
    [HttpPost]
    public async Task<IActionResult> Create(ApplicationRequest req)
    {
        var userId = CurrentUserId();
        var listing = await _db.Listings.FindAsync(req.ListingId);
        if (listing == null) return NotFound("Listing not found.");
        if (listing.OwnerId == userId) return BadRequest("You can't apply for your own pet.");
        if (listing.Status != ListingStatus.Available) return BadRequest("This pet has already been adopted.");
        if (await _db.Applications.AnyAsync(a => a.ListingId == listing.Id && a.ApplicantId == userId))
            return Conflict("You have already applied for this pet.");

        var application = new Application { ApplicantId = userId, OwnerId = listing.OwnerId, ListingId = listing.Id };
        _db.Applications.Add(application);

        // tells the owner about it, and clicking the notification opens the page where they review it
        _db.Notifications.Add(new Notification
        {
            RecipientId = listing.OwnerId,
            ActorId = userId,
            Application = application,
            DescriptionIndex = 1,   // "You received an application for {pet}! Click to review."
            Link = $"/profile/{listing.OwnerId}/listings",
        });
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // get /api/application, which gives the applications that the logged-in user has sent, with the newest first
    [HttpGet]
    public async Task<IActionResult> GetMine()
    {
        var userId = CurrentUserId();
        var applications = await _db.Applications
            .Include(a => a.Listing)
            .Where(a => a.ApplicantId == userId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();

        return Ok(applications.Select(a => new
        {
            a.Id, a.ListingId, a.Listing.PetName, PhotoUrl = a.Listing.PhotoUrls[0], a.CreatedAt, a.Status,
        }));
    }

    // get /api/application/received, which gives the applications for the logged-in user's own pets, with the newest first
    [HttpGet("received")]
    public async Task<IActionResult> GetReceived()
    {
        var userId = CurrentUserId();
        var applications = await _db.Applications
            .Include(a => a.Applicant)
            .Where(a => a.OwnerId == userId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();

        return Ok(applications.Select(a => new
        {
            a.Id, a.ListingId, a.Applicant.FirstName, a.Applicant.LastName, a.Applicant.ProfilePictureUrl,
            a.CreatedAt, a.Status,
        }));
    }

    // get /api/application/{id}, which gives the pet's owner the applicant's details, read from their profile
    // each time instead of being saved, so that revoking the application is what ends the owner's access to them
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var application = await _db.Applications
            .Include(a => a.Applicant)
            .Include(a => a.Listing)
            .FirstOrDefaultAsync(a => a.Id == id);
        if (application == null) return NotFound("Application not found.");
        if (application.OwnerId != CurrentUserId())
            return StatusCode(403, "Only the pet's owner can see this application.");

        var user = application.Applicant;
        return Ok(new
        {
            application.Id, application.ApplicantId, application.Listing.PetName, application.Status,
            user.FirstName, user.LastName, user.ProfilePictureUrl, Age = ProfileController.AgeOf(user.DateOfBirth),
            user.Address, user.City, user.State, user.Country, user.NumberOfAnimals, user.AnimalTypes,
        });
    }

    // put /api/application/{id}/approve, which only the pet's owner can do, and since it doesn't close the listing,
    // several people can be approved for the same pet
    [HttpPut("{id:int}/approve")]
    public async Task<IActionResult> Approve(int id)
    {
        var application = await _db.Applications.FindAsync(id);
        if (application == null) return NotFound("Application not found.");
        if (application.OwnerId != CurrentUserId())
            return StatusCode(403, "Only the pet's owner can approve this application.");

        if (application.Status == ApplicationStatus.Approved) return NoContent();   // so that it only notifies once

        application.Status = ApplicationStatus.Approved;

        // tells the applicant about it, and clicking the notification opens the owner's profile
        _db.Notifications.Add(new Notification
        {
            RecipientId = application.ApplicantId,
            ActorId = application.OwnerId,
            ApplicationId = application.Id,
            DescriptionIndex = 2,   // "Your application for {pet} was approved! Contact the owner now!"
            Link = $"/profile/{application.OwnerId}",
        });
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // put /api/application/{id}/remove-approval, where the pet's owner sets an approved application back to pending, so
    // that they can check it again after approving by accident
    [HttpPut("{id:int}/remove-approval")]
    public async Task<IActionResult> RemoveApproval(int id)
    {
        var application = await _db.Applications.FindAsync(id);
        if (application == null) return NotFound("Application not found.");
        if (application.OwnerId != CurrentUserId())
            return StatusCode(403, "Only the pet's owner can remove this approval.");

        application.Status = ApplicationStatus.Pending;

        // the notification about the approval isn't true anymore
        _db.Notifications.RemoveRange(_db.Notifications.Where(n => n.ApplicationId == id && n.DescriptionIndex == 2));
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // delete /api/application/{id}, which is how an applicant revokes their application and how the pet's owner rejects it
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var application = await _db.Applications.FindAsync(id);
        if (application == null) return NotFound("Application not found.");
        if (application.ApplicantId != CurrentUserId() && application.OwnerId != CurrentUserId())
            return StatusCode(403, "Only the applicant or the pet's owner can delete this application.");

        _db.Applications.Remove(application);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // reads the user's id from the login cookie
    private int CurrentUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}

// the json the frontend sends, where invalid input gets an automatic 400 error
public record ApplicationRequest(int ListingId);
