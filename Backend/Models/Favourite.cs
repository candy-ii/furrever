using Microsoft.EntityFrameworkCore;

namespace Backend.Models;

// one user's favourite pet, which disappears by itself when either the user or the listing is deleted
[Index(nameof(UserId), nameof(ListingId), IsUnique = true)] // the same pet can't be favourited twice by the same user
public class Favourite
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int ListingId { get; set; }
    public Listing Listing { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
