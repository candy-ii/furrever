using System.Text.Json.Serialization;

namespace Backend.Models;

// one user's application for one pet, which links the applicant, the listing's owner and the listing together
public class Application
{
    public int Id { get; set; }

    // the user who applied, which is set from the login and never typed in
    public int ApplicantId { get; set; }
    public User Applicant { get; set; } = null!;

    // the user who created the listing, which is copied from the listing when the application is made
    public int OwnerId { get; set; }
    public User Owner { get; set; } = null!;

    // the pet being applied for
    public int ListingId { get; set; }
    public Listing Listing { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow; // when the user applied
    public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;
}

// whether the owner has approved the application yet, where rejecting deletes it instead of having its own status, and which is sent and received as text such as "Pending" instead of a number
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ApplicationStatus
{
    Pending,
    Approved
}
