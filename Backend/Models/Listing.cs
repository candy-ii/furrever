using System.Text.Json.Serialization;

namespace Backend.Models;

// one pet needing adoption
public class Listing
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
    public ListingStatus Status { get; set; } = ListingStatus.Available;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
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

// FR8: the owner switches between the two by hand, and only available pets are listed and can be applied for
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ListingStatus
{
    Available,
    Adopted
}
