// FR15: Users can edit info, toggle visibility for only applied listings or all users,
// toggle looking for a new pet or to foster on profile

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
        user.LookingToFoster = req.LookingToFoster;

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
        user.NumberOfAnimals, user.AnimalTypes, user.LookingToAdopt, user.LookingToFoster,
    };
}

// the json the frontend sends, where invalid input gets an automatic 400 error
public record UpdateProfileRequest(
    [Required, EmailAddress] string Email,
    [Required] string FirstName,
    [Required] string LastName,
    [Required, MinimumAge(13)] DateOnly? DateOfBirth,
    [Required] string City,
    [Required] string State,
    [Required] string Country,
    string? Address,
    string? ProfilePictureUrl,
    [Range(0, int.MaxValue)] int? NumberOfAnimals,
    List<string>? AnimalTypes,
    bool LookingToAdopt,
    bool LookingToFoster,
    string? CurrentPassword);   // only needed when the email changes

public record ChangePasswordRequest(
    [Required] string CurrentPassword,
    [Required, MinLength(8)] string NewPassword);

public record DeleteAccountRequest(
    [Required] string CurrentPassword);
