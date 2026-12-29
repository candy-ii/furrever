using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace Backend.Models;

// one fundraiser for a pet, where the amount raised isn't stored, since it is always the sum of its donations
public class Fundraiser
{
    public int Id { get; set; }

    // the user who created the fundraiser, which is set from the login and never typed in, and where the id and name are
    // plain copies instead of a link to the Users table, so that the record stays complete if the account is deleted
    public int CreatorId { get; set; }
    public string CreatorFirstName { get; set; } = "";
    public string CreatorLastName { get; set; } = "";

    public string PetName { get; set; } = "";
    public Species Species { get; set; }
    public string? OtherSpecies { get; set; } // only filled in when Species is Other

    [Precision(10, 2)] // two decimals, like money has
    public decimal GoalAmount { get; set; }

    public string Description { get; set; } = "";
    public List<string> PhotoUrls { get; set; } = new(); // at least one, which the controller checks
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // only fundraisers that are both approved and open are listed on the page
    public FundraiserStatus Status { get; set; } = FundraiserStatus.Pending;

    // whether it still takes donations, which its creator can turn off for good, and which also turns off by itself when they
    // delete their account
    public bool IsOpen { get; set; } = true;

    public List<Donation> Donations { get; set; } = new();
}

// whether an admin has approved the fundraiser yet, where rejecting deletes it instead of having its own status, and which is
// sent and received as text such as "Pending" instead of a number
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum FundraiserStatus
{
    Pending,
    Approved
}
