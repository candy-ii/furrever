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

// Sign up, log in, log out, and "who am I". Logins are kept in a cookie
// that the browser sends back automatically on every request.
[ApiController]
[Route("api/[controller]")]   // -> /api/auth
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly PasswordHasher<User> _hasher = new();

    public AuthController(AppDbContext db) => _db = db;

    // POST /api/auth/register
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest req)
    {
        var email = req.Email.Trim().ToLowerInvariant();
        if (await _db.Users.AnyAsync(u => u.Email == email))
            return Conflict("Email already in use.");

        var user = new User
        {
            Email = email,
            FirstName = req.FirstName.Trim(),
            LastName = req.LastName.Trim(),
            DateOfBirth = req.DateOfBirth!.Value,
            City = req.City.Trim(),
            State = req.State.Trim(),
            Country = req.Country.Trim(),
        };
        user.PasswordHash = _hasher.HashPassword(user, req.Password);
        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        await SignIn(user);
        return Ok(ToResponse(user));
    }

    // POST /api/auth/login
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest req)
    {
        var email = req.Email.Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);

        // Same message whether the email or the password is wrong, so nobody
        // can use this to find out which emails have accounts.
        if (user == null ||
            _hasher.VerifyHashedPassword(user, user.PasswordHash, req.Password) == PasswordVerificationResult.Failed)
            return Unauthorized("Invalid email or password.");

        await SignIn(user);
        return Ok(ToResponse(user));
    }

    // POST /api/auth/logout
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return NoContent();
    }

    // GET /api/auth/me -> the logged-in user, or 401 if not logged in
    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = await _db.Users.FindAsync(id);
        if (user == null) return Unauthorized();   // account was deleted
        return Ok(ToResponse(user));
    }

    // Puts the user's id in the login cookie. IsPersistent keeps them logged
    // in after the browser closes, until the cookie expires (see Program.cs).
    private Task SignIn(User user)
    {
        var claims = new List<Claim> { new(ClaimTypes.NameIdentifier, user.Id.ToString()) };
        if (user.IsAdmin) claims.Add(new Claim(ClaimTypes.Role, "Admin"));

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        return HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties { IsPersistent = true });
    }

    // What the frontend gets back. Never includes PasswordHash.
    private static object ToResponse(User user) => new { user.Id, user.Email, user.FirstName, user.LastName, user.IsAdmin };
}

// The JSON the frontend sends. Invalid input gets an automatic 400 error.
public record RegisterRequest(
    [Required, EmailAddress(ErrorMessage = "Please enter a valid email address.")] string Email,
    [Required, MinLength(8, ErrorMessage = "The password must be at least 8 characters long.")] string Password,
    [Required] string FirstName,
    [Required] string LastName,
    [Required, MinimumAge(13)] DateOnly? DateOfBirth,
    [Required] string City,
    [Required] string State,
    [Required] string Country);

public record LoginRequest(
    [Required] string Email,
    [Required] string Password);

// rejects a birth date unless the person is at least this many years old, which
// also rules out birth dates in the future, while a missing date is left to [Required]
public class MinimumAgeAttribute(int years) : ValidationAttribute($"You must be at least {years} years old.")
{
    public override bool IsValid(object? value) =>
        value is not DateOnly dateOfBirth ||
        dateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-years);
}
