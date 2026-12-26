using Microsoft.EntityFrameworkCore;

namespace Backend.Models;

// FR13: the private chat between two users, which is created with their first message, and where the ids are plain copies
// instead of a link to the Users table, so that one of them can still read it after the other has deleted their account
[Index(nameof(User1Id), nameof(User2Id), IsUnique = true)] // two users only ever have one conversation
public class Conversation
{
    public int Id { get; set; }

    // the lower id is always User1Id, so that the same two users can't end up with a second one in the other order
    public int User1Id { get; set; }
    public int User2Id { get; set; }

    public List<Message> Messages { get; set; } = new();
}
