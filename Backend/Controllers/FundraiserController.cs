using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

// FR17: anyone, guests included, can browse the approved fundraisers that are open and donate to them, while creating one
// needs a login, only an admin can approve or reject it, and only its creator can close or delete it
[ApiController]
[Route("api/[controller]")]   // becomes /api/fundraiser
public class FundraiserController : ControllerBase
{
    private readonly AppDbContext _db;

    public FundraiserController(AppDbContext db) => _db = db;

    // get /api/fundraiser?skip=0&take=6, which returns one batch of approved and open fundraisers, where skip is how many the page
    // already shows, and the rest are optional, such as &search=luna&species=Dog&sort=AmountLeft
    [HttpGet]
    public async Task<IActionResult> GetAll(
        string? search, Species? species, FundraiserSort sort = FundraiserSort.Newest, int skip = 0, int take = 6)
    {
        var query = _db.Fundraisers.Where(f => f.Status == FundraiserStatus.Approved && f.IsOpen);
        if (species != null) query = query.Where(f => f.Species == species);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var text = search.Trim().ToLower();
            query = query.Where(f =>
                f.PetName.ToLower().Contains(text) ||
                f.OtherSpecies!.ToLower().Contains(text) ||
                f.Description.ToLower().Contains(text));
        }

        query = sort switch
        {
            // the closest to its goal first, with the ones that already met it at the end
            FundraiserSort.AmountLeft => query
                .OrderBy(f => f.Donations.Sum(d => d.Amount) >= f.GoalAmount)
                .ThenBy(f => f.GoalAmount - f.Donations.Sum(d => d.Amount))
                .ThenByDescending(f => f.CreatedAt),
            FundraiserSort.Goal => query.OrderBy(f => f.GoalAmount).ThenByDescending(f => f.CreatedAt),
            _ => query.OrderByDescending(f => f.CreatedAt),
        };

        var fundraisers = await query
            .Skip(skip)
            .Take(take)
            .Include(f => f.Donations)
            .ToListAsync();
        return Ok(fundraisers.Select(ToResponse));
    }

    // get /api/fundraiser/mine, which gives every fundraiser the logged-in user has created, with the newest first
    [Authorize]
    [HttpGet("mine")]
    public async Task<IActionResult> GetMine()
    {
        var userId = CurrentUserId();
        var fundraisers = await _db.Fundraisers
            .Include(f => f.Donations)
            .Where(f => f.CreatorId == userId)
            .OrderByDescending(f => f.CreatedAt)
            .ToListAsync();
        return Ok(fundraisers.Select(ToResponse));
    }

    // get /api/fundraiser/donations, which gives every donation the logged-in user has made, with the newest first,
    // including the ones to fundraisers that have closed since
    [Authorize]
    [HttpGet("donations")]
    public async Task<IActionResult> GetMyDonations()
    {
        var userId = CurrentUserId().ToString();
        var donations = await _db.Donations
            .Include(d => d.Fundraiser)
            .Where(d => d.DonorId == userId)
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync();
        return Ok(donations.Select(d => new
        {
            d.Id, d.FundraiserId, d.Fundraiser.PetName, PhotoUrl = d.Fundraiser.PhotoUrls[0],
            d.Amount, d.Comment, d.CreatedAt,
        }));
    }

    // get /api/fundraiser/{id}, where one that is closed or not approved can only be seen by its creator, its
    // donors and admins
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var fundraiser = await _db.Fundraisers
            .Include(f => f.Donations)
            .FirstOrDefaultAsync(f => f.Id == id);
        if (fundraiser == null) return NotFound("Fundraiser not found.");

        var userId = CurrentUserId();
        var isPublic = fundraiser.Status == FundraiserStatus.Approved && fundraiser.IsOpen;
        var isInvolved = fundraiser.CreatorId == userId ||
            fundraiser.Donations.Any(d => d.DonorId == userId.ToString());
        if (!isPublic && !isInvolved && !User.IsInRole("Admin")) return NotFound("Fundraiser not found.");

        return Ok(new
        {
            Fundraiser = ToResponse(fundraiser),
            RecentDonations = fundraiser.Donations
                .OrderByDescending(d => d.CreatedAt)
                .Take(3)
                .Select(d => new { d.Id, d.DonorFirstName, d.Amount, d.Comment }),
        });
    }

    // post /api/fundraiser, where the logged-in user becomes the creator
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(FundraiserRequest req)
    {
        var user = await _db.Users.FindAsync(CurrentUserId());
        if (user == null) return Unauthorized();   // happens if the account was deleted after logging in

        if (req.Species == Species.Other && string.IsNullOrWhiteSpace(req.OtherSpecies))
            return BadRequest("Please write the species when choosing Other.");

        var photoUrls = (req.PhotoUrls ?? new())
            .Where(url => !string.IsNullOrWhiteSpace(url))
            .Select(url => url.Trim())
            .ToList();
        if (photoUrls.Count == 0) return BadRequest("At least one photo is required.");

        var fundraiser = new Fundraiser
        {
            CreatorId = user.Id,
            CreatorFirstName = user.FirstName,
            CreatorLastName = user.LastName,
            PetName = req.PetName.Trim(),
            Species = req.Species!.Value,
            OtherSpecies = req.Species == Species.Other ? req.OtherSpecies!.Trim() : null,
            GoalAmount = req.GoalAmount!.Value,
            Description = req.Description.Trim(),
            PhotoUrls = photoUrls,
        };
        _db.Fundraisers.Add(fundraiser);
        await _db.SaveChangesAsync();

        return Ok(ToResponse(fundraiser));
    }

    // put /api/fundraiser/{id}/approve, which puts it on the fundraisers page
    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}/approve")]
    public async Task<IActionResult> Approve(int id)
    {
        var fundraiser = await FindPending(id);
        if (fundraiser == null) return NotFound("This fundraiser is no longer waiting for approval.");

        fundraiser.Status = FundraiserStatus.Approved;
        _db.Notifications.Add(new Notification
        {
            RecipientId = fundraiser.CreatorId, DescriptionIndex = 12, Link = $"/fundraisers/{id}",
        });
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // put /api/fundraiser/{id}/reject, which deletes it, and which can't delete any donations, since only approved ones
    // receive them
    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}/reject")]
    public async Task<IActionResult> Reject(int id)
    {
        var fundraiser = await FindPending(id);
        if (fundraiser == null) return NotFound("This fundraiser is no longer waiting for approval.");

        _db.Fundraisers.Remove(fundraiser);
        _db.Notifications.Add(new Notification { RecipientId = fundraiser.CreatorId, DescriptionIndex = 13 });
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // put /api/fundraiser/{id}/close, which is permanent, so there is no way to open it again
    [Authorize]
    [HttpPut("{id:int}/close")]
    public async Task<IActionResult> Close(int id)
    {
        var fundraiser = await _db.Fundraisers.FindAsync(id);
        if (fundraiser == null) return NotFound("Fundraiser not found.");
        if (fundraiser.CreatorId != CurrentUserId())
            return StatusCode(403, "Only the fundraiser's creator can close it.");

        fundraiser.IsOpen = false;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // delete /api/fundraiser/{id}, which works in every state as long as nobody has donated, since donations are financial records
    [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var fundraiser = await _db.Fundraisers.FindAsync(id);
        if (fundraiser == null) return NotFound("Fundraiser not found.");
        if (fundraiser.CreatorId != CurrentUserId())
            return StatusCode(403, "Only the fundraiser's creator can delete it.");
        if (await _db.Donations.AnyAsync(d => d.FundraiserId == id))
            return BadRequest("A fundraiser that has received donations can't be deleted.");

        _db.Fundraisers.Remove(fundraiser);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // post /api/fundraiser/{id}/donate, which guests can use too, and which only records the donation, since no real
    // payment is made
    [HttpPost("{id:int}/donate")]
    public async Task<IActionResult> Donate(int id, DonationRequest req)
    {
        var fundraiser = await _db.Fundraisers.Include(f => f.Donations).FirstOrDefaultAsync(f => f.Id == id);
        if (fundraiser == null || fundraiser.Status != FundraiserStatus.Approved)
            return NotFound("Fundraiser not found.");
        if (!fundraiser.IsOpen) return BadRequest("This fundraiser is closed.");
        if (fundraiser.CreatorId == CurrentUserId()) return BadRequest("You can't donate to your own fundraiser.");

        var user = await _db.Users.FindAsync(CurrentUserId());   // null for guests
        if (user == null && (string.IsNullOrWhiteSpace(req.FirstName) || string.IsNullOrWhiteSpace(req.LastName)))
            return BadRequest("Please enter your first and last name.");

        var raisedBefore = fundraiser.Donations.Sum(d => d.Amount);
        var donation = new Donation
        {
            Fundraiser = fundraiser,
            DonorId = user?.Id.ToString() ?? "guest",
            DonorFirstName = user?.FirstName ?? req.FirstName!.Trim(),
            DonorLastName = user?.LastName ?? req.LastName!.Trim(),
            Amount = Math.Round(req.Amount!.Value, 2),
            Comment = string.IsNullOrWhiteSpace(req.Comment) ? null : req.Comment.Trim(),
        };
        _db.Donations.Add(donation);

        // the number is the position of the text in Notification.Descriptions
        if (user != null) Notify(user.Id, fundraiser.CreatorId, 3, donation);
        Notify(fundraiser.CreatorId, user?.Id, 4, donation);

        // only the donation that takes the total past the goal sends these, so that they are sent once
        if (raisedBefore < fundraiser.GoalAmount && raisedBefore + donation.Amount >= fundraiser.GoalAmount)
        {
            Notify(fundraiser.CreatorId, null, 5, donation);

            // every donor who has an account gets one, however many times they donated, leaving out deleted accounts
            var donorIds = fundraiser.Donations
                .Append(donation)
                .Where(d => d.DonorId != "guest")
                .Select(d => int.Parse(d.DonorId))
                .ToList();
            var donors = await _db.Users.Where(u => donorIds.Contains(u.Id)).ToListAsync();
            foreach (var donor in donors) Notify(donor.Id, fundraiser.CreatorId, 6, donation);
        }

        await _db.SaveChangesAsync();
        return NoContent();
    }

    // gives nothing when it was already decided, or closed or deleted by its creator in the meantime
    private Task<Fundraiser?> FindPending(int id) =>
        _db.Fundraisers.FirstOrDefaultAsync(f => f.Id == id && f.Status == FundraiserStatus.Pending && f.IsOpen);

    // prepares one notification about a donation, which is saved together with the donation, and which opens the
    // fundraiser when it is clicked
    private void Notify(int recipientId, int? actorId, int descriptionIndex, Donation donation) =>
        _db.Notifications.Add(new Notification
        {
            RecipientId = recipientId,
            ActorId = actorId,
            DescriptionIndex = descriptionIndex,
            Donation = donation,
            Link = $"/fundraisers/{donation.Fundraiser.Id}",
        });

    // reads the user's id from the login cookie, or returns 0 for guests, which never matches a real id
    private int CurrentUserId() =>
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

    // what the frontend gets back, where the amount raised is added up from the donations each time
    private static object ToResponse(Fundraiser fundraiser) => new
    {
        fundraiser.Id, fundraiser.CreatorId, CreatorName = fundraiser.CreatorFirstName,
        fundraiser.PetName, fundraiser.Species, fundraiser.OtherSpecies, fundraiser.GoalAmount,
        AmountRaised = fundraiser.Donations.Sum(d => d.Amount),
        fundraiser.Description, fundraiser.PhotoUrls, fundraiser.Status, fundraiser.IsOpen, fundraiser.CreatedAt,
    };
}

// the choices for "Sort by", which are sent in the link by name
public enum FundraiserSort
{
    Newest,
    AmountLeft,
    Goal
}

// the json the frontend sends, where invalid input gets an automatic 400 error
public record FundraiserRequest(
    [Required] string PetName,
    [Required] Species? Species,
    string? OtherSpecies,   // required only when Species is Other, which Create checks
    [Required, Range(1.0, 1000000.0, ErrorMessage = "The goal must be between 1 and 1,000,000.")] decimal? GoalAmount,
    [Required] string Description,
    List<string>? PhotoUrls);

public record DonationRequest(
    [Required, Range(0.01, 1000000.0, ErrorMessage = "The donation must be more than 0, and at most 1,000,000.")] decimal? Amount,
    string? FirstName,   // both names are only used for guests, since users have theirs in their account
    string? LastName,
    [StringLength(300, ErrorMessage = "The comment can be at most 300 characters long.")] string? Comment);
