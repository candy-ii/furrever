namespace Backend.Models;

// one notification for one user, which is kept after it is read, so that it still shows in their list
public class Notification
{
    // the preset texts, one for each type of notification, which follow the name of the user who caused it, and where
    // new ones must only be added at the end, since saved notifications remember their text by its position in this array
    public static readonly string[] Descriptions = ["replied to your thread."];

    public int Id { get; set; }

    // the user who receives the notification
    public int RecipientId { get; set; }
    public User Recipient { get; set; } = null!;

    // the user who caused the notification, such as whoever replied to a thread, whose picture is shown next to it
    public int ActorId { get; set; }
    public User Actor { get; set; } = null!;

    public int DescriptionIndex { get; set; } // the position of this notification's text in Descriptions
    public string? Link { get; set; } // the page that clicking the notification opens, such as "/forum/3"
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsRead { get; set; }
}
