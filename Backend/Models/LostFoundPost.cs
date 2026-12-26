using System.Text.Json.Serialization;

namespace Backend.Models;

// FR5: one post about a missing pet, which is deleted together with its creator's account
public class LostFoundPost
{
    public int Id { get; set; }

    // the user who created the post, which is set from the login and never typed in
    public int CreatorId { get; set; }
    public User Creator { get; set; } = null!;

    public string PetName { get; set; } = "";
    public string Description { get; set; } = "";
    public List<string> PhotoUrls { get; set; } = new(); // at least one, which the controller checks

    // where the pet went missing, which the form fills in from the user's profile, but which can be somewhere else
    public string City { get; set; } = "";
    public string State { get; set; } = "";
    public string Country { get; set; } = "";
    public DateOnly LastSeen { get; set; } // the day the pet was last seen, which can be earlier than the post itself

    public LostFoundStatus Status { get; set; } = LostFoundStatus.Missing;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

// the creator switches between the two by hand, where found means that the pet is back home, and it is sent and received
// as text such as "Missing" instead of a number
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum LostFoundStatus
{
    Missing,
    Found
}
