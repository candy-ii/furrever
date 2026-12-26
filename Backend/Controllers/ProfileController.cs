// FR15: Users can edit info, toggle visibility for only applied listings or all users,
// toggle looking for a new pet on profile

using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

// every endpoint here needs a login and only ever works on the logged-in user's own account
[ApiController]
[Authorize]
[Route("api/[controller]")]   // becomes /api/profile
public class ProfileController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly PasswordHasher<User> _hasher = new();

    public ProfileController(AppDbContext db) => _db = db;

    // get /api/profile
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var user = await CurrentUser();
        if (user == null) return Unauthorized();
        return Ok(ToResponse(user));
    }

    // get /api/profile/{id}, which gives the owner their full profile, gives other logged-in users
    // a reduced profile when it is public or when an approved application links the two, and otherwise refuses with a 403, while logged-out
    // visitors never reach this because [Authorize] answers them with a 401 first
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var viewer = await CurrentUser();
        if (viewer == null) return Unauthorized();
        if (viewer.Id == id) return Ok(ToResponse(viewer));

        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound("Profile not found.");

        // a pet's owner and an applicant can always see each other once the application is approved, but never while
        // it is still pending, so that they can get in touch
        var approved = await _db.Applications.AnyAsync(a =>
            a.Status == ApplicationStatus.Approved &&
            ((a.OwnerId == id && a.ApplicantId == viewer.Id) || (a.OwnerId == viewer.Id && a.ApplicantId == id)));
        if (user.Visibility != ProfileVisibility.AllUsers && !approved)
            return StatusCode(403, "This profile is private.");
        return Ok(ToPublicResponse(user));
    }

    // put /api/profile
    [HttpPut]
    public async Task<IActionResult> Update(UpdateProfileRequest req)
    {
        var user = await CurrentUser();
        if (user == null) return Unauthorized();

        // changing the email needs the current password, since the email is what
        // the account is logged into with
        var email = req.Email.Trim().ToLowerInvariant();
        if (email != user.Email)
        {
            if (!PasswordMatches(user, req.CurrentPassword))
                return BadRequest("Current password is incorrect.");
            if (await _db.Users.AnyAsync(u => u.Email == email))
                return Conflict("Email already in use.");
            user.Email = email;
        }

        user.FirstName = req.FirstName.Trim();
        user.LastName = req.LastName.Trim();
        user.DateOfBirth = req.DateOfBirth!.Value;
        user.City = req.City.Trim();
        user.State = req.State.Trim();
        user.Country = req.Country.Trim();
        user.Address = EmptyToNull(req.Address);
        user.ProfilePictureUrl = EmptyToNull(req.ProfilePictureUrl);
        user.NumberOfAnimals = req.NumberOfAnimals;
        user.AnimalTypes = req.AnimalTypes ?? new();
        user.LookingToAdopt = req.LookingToAdopt;
        user.Visibility = req.Visibility!.Value;

        await _db.SaveChangesAsync();
        return Ok(ToResponse(user));
    }

    // put /api/profile/password
    [HttpPut("password")]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest req)
    {
        var user = await CurrentUser();
        if (user == null) return Unauthorized();
        if (!PasswordMatches(user, req.CurrentPassword))
            return BadRequest("Current password is incorrect.");

        user.PasswordHash = _hasher.HashPassword(user, req.NewPassword);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // delete /api/profile
    [HttpDelete]
    public async Task<IActionResult> Delete(DeleteAccountRequest req)
    {
        var user = await CurrentUser();
        if (user == null) return Unauthorized();
        if (!PasswordMatches(user, req.CurrentPassword))
            return BadRequest("Current password is incorrect.");

        // the user's fundraisers and their donations stay in the database as records, but stop taking donations
        var fundraisers = await _db.Fundraisers.Where(f => f.CreatorId == user.Id).ToListAsync();
        foreach (var fundraiser in fundraisers) fundraiser.IsOpen = false;

        // conversations stay for the other person, and are only deleted once both of them have deleted their accounts
        _db.Conversations.RemoveRange(_db.Conversations.Where(c =>
            (c.User1Id == user.Id && !_db.Users.Any(u => u.Id == c.User2Id)) ||
            (c.User2Id == user.Id && !_db.Users.Any(u => u.Id == c.User1Id))));

        _db.Users.Remove(user);
        await _db.SaveChangesAsync();
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return NoContent();
    }

    // finds the logged-in user from the id stored in the login cookie, returning null
    // if that account no longer exists
    private async Task<User?> CurrentUser()
    {
        var id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        return await _db.Users.FindAsync(id);
    }

    private bool PasswordMatches(User user, string? password) =>
        password != null &&
        _hasher.VerifyHashedPassword(user, user.PasswordHash, password) != PasswordVerificationResult.Failed;

    // turns a blank optional field into null, so that "not filled in" is always stored the same way
    private static string? EmptyToNull(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    // the full profile, which never includes PasswordHash
    private static object ToResponse(User user) => new
    {
        user.Id, user.Email, user.FirstName, user.LastName, user.DateOfBirth,
        user.City, user.State, user.Country, user.Address, user.ProfilePictureUrl,
        user.NumberOfAnimals, user.AnimalTypes, user.LookingToAdopt,
        user.Visibility,
    };

    // what other users see on a public profile, which leaves out the email, the birth date, the city,
    // the state and the address, and sends the age instead so that the birth date never leaves the server
    private static object ToPublicResponse(User user) => new
    {
        user.Id, user.FirstName, user.LastName, Age = AgeOf(user.DateOfBirth),
        user.Country, user.ProfilePictureUrl, user.NumberOfAnimals, user.AnimalTypes,
        user.LookingToAdopt,
    };

    // counts full years, taking one off when this year's birthday hasn't happened yet, and is shared with
    // ApplicationController, which is why it isn't private
    internal static int AgeOf(DateOnly dateOfBirth)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var age = today.Year - dateOfBirth.Year;
        if (dateOfBirth > today.AddYears(-age)) age--;
        return age;
    }
}

// the json the frontend sends, where invalid input gets an automatic 400 error
public record UpdateProfileRequest(
    [Required, EmailAddress(ErrorMessage = "Please enter a valid email address.")] string Email,
    [Required] string FirstName,
    [Required] string LastName,
    [Required, MinimumAge(13)] DateOnly? DateOfBirth,
    [Required] string City,
    [Required] string State,
    [Required] string Country,
    string? Address,
    string? ProfilePictureUrl,
    [Range(0, int.MaxValue, ErrorMessage = "The number of animals can't be negative.")] int? NumberOfAnimals,
    List<string>? AnimalTypes,
    bool LookingToAdopt,
    [Required] ProfileVisibility? Visibility,
    string? CurrentPassword);   // only needed when the email changes

public record ChangePasswordRequest(
    [Required(ErrorMessage = "Please enter your current password.")] string CurrentPassword,
    [Required(ErrorMessage = "Please enter a new password."), MinLength(8, ErrorMessage = "The password must be at least 8 characters long.")] string NewPassword);

public record DeleteAccountRequest(
    [Required(ErrorMessage = "Please enter your current password.")] string CurrentPassword);
