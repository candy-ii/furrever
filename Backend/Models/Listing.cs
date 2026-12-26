using System.Text.Json.Serialization;

namespace Backend.Models;

// the details that every listing about a pet has, whichever kind it is, and since this class is
// abstract it is never created by itself, only as one of the kinds below it; EF stores every kind in
// one Listings table, with a hidden "Discriminator" column recording which kind each row is
public abstract class Listing
{
    public int Id { get; set; }

    // the user who created the listing, which is set from the login and never typed in
    public int OwnerId { get; set; }
    public User Owner { get; set; } = null!;

    public string PetName { get; set; } = "";
    public Species Species { get; set; }
    public string? OtherSpecies { get; set; } // only filled in when Species is Other
    public string? Breed { get; set; }
    public Sex Sex { get; set; }
    public AgeGroup AgeGroup { get; set; }
    public string? Age { get; set; } // free text such as "1 year 2 months", since exact ages are often unknown
    public string Description { get; set; } = "";
    public string Diet { get; set; } = "";
    public List<string> PhotoUrls { get; set; } = new(); // at least one, which the controller checks
    public string? ExtraInfo { get; set; } // anything that isn't part of the description, like allergies or habits
    public ListingStatus Status { get; set; } = ListingStatus.Active;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class AdoptionListing : Listing
{
    // the users who applied to adopt this pet, which EF keeps in its own hidden two-column table
    // (listing id, user id), so that a pair disappears by itself when either side is deleted
    public List<User> AdoptionApplicants { get; set; } = new();
}

// the enums below are sent and received as text such as "Dog" instead of numbers, which is easier to read

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum Species
{
    Dog,
    Cat,
    Bird,
    Rabbit,
    Other
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum Sex
{
    Male,
    Female,
    Unknown
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum AgeGroup
{
    Baby,
    YoungAdult,
    Adult,
    Senior
}

// only Active exists for now, and more statuses will be added later
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ListingStatus
{
    Active
}
