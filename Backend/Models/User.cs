using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace Backend.Models;

[Index(nameof(Email), IsUnique = true)] // no two accounts can share an email
public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public DateOnly DateOfBirth { get; set; } // age is calculated from this, so it never goes stale
    public string City { get; set; } = "";
    public string State { get; set; } = "";
    public string Country { get; set; } = "";

    // these stay null until the user fills them in after signing up, which is
    // how the frontend will know that the profile is not finished yet
    public string? Address { get; set; }
    public string? ProfilePictureUrl { get; set; }
    public int? NumberOfAnimals { get; set; }
    public List<string> AnimalTypes { get; set; } = new();

    // FR15
    public ProfileVisibility Visibility { get; set; } = ProfileVisibility.AppliedListingsOnly;
    public bool LookingToAdopt { get; set; }

    // Admin role (FR18, FR19, FR20)
    public bool IsAdmin { get; set; } = false;
}

// FR15
[JsonConverter(typeof(JsonStringEnumConverter))] // sent and received as "AllUsers" instead of 1, which is easier to read
public enum ProfileVisibility
{
    AppliedListingsOnly,
    AllUsers
}