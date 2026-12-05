using Microsoft.EntityFrameworkCore;

namespace Backend.Models;

[Index(nameof(Email), IsUnique = true)] // no two accounts can share an email
public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = "";
    public string Name { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public DateOnly DateOfBirth { get; set; } // age is calculated from this, so it never goes stale
    public double? Latitude { get; set; }  // for geo search; null = location not set
    public double? Longitude { get; set; }
    public string Address { get; set; } = "";
    public string ProfilePictureUrl { get; set; } = "";
    public int NumberOfAnimals { get; set; }
    public List<string> AnimalTypes { get; set; } = new();

    // FR15
    public ProfileVisibility Visibility { get; set; } = ProfileVisibility.AppliedListingsOnly;
    public bool LookingToAdopt { get; set; }
    public bool LookingToFoster { get; set; }
}

// FR15
public enum ProfileVisibility
{
    AppliedListingsOnly,
    AllUsers
}