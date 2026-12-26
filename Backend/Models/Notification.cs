namespace Backend.Models;

// one notification for one user, which is kept after it is read, so that it still shows in their list
public class Notification
{
    // the preset texts, one for each type of notification, where new ones must only be added at the end,
    // since saved notifications remember their text by its position in this array
    public static readonly string[] Descriptions = [];

    public int Id { get; set; }

    // the user who receives the notification
    public int RecipientId { get; set; }
    public User Recipient { get; set; } = null!;

    // the user who caused the notification, such as whoever favourited a listing, whose picture is shown next to it
    public int ActorId { get; set; }
    public User Actor { get; set; } = null!;

    public int DescriptionIndex { get; set; } // the position of this notification's text in Descriptions
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsRead { get; set; }
}
