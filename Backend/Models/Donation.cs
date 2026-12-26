using Microsoft.EntityFrameworkCore;

namespace Backend.Models;

// one donation to one fundraiser, which is a financial record, so nothing in the site ever deletes it
public class Donation
{
    public int Id { get; set; } // the transaction id

    public int FundraiserId { get; set; }
    [DeleteBehavior(DeleteBehavior.Restrict)] // the database refuses to delete a fundraiser that has donations
    public Fundraiser Fundraiser { get; set; } = null!;

    // the id of the user who donated, or "guest" for someone who isn't logged in, which is why it is text, and it isn't
    // linked to the Users table, so that the record stays complete if the account is deleted
    public string DonorId { get; set; } = "guest";

    // copied from the user's account, or typed in by a guest
    public string DonorFirstName { get; set; } = "";
    public string DonorLastName { get; set; } = "";

    [Precision(10, 2)] // two decimals, like money has
    public decimal Amount { get; set; }

    public string? Comment { get; set; } // shown on the fundraiser's page next to the donor's first name
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
