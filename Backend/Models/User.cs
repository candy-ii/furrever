namespace Backend.Models;

public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = "";
    public string Name { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public int Age { get; set; }
    public string Location { get; set; } = ""; // this will be for geo search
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