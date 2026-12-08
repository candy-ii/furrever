namespace Backend.Models;

// In-app notification for thread authors (new reply) and Admins (new report).
public class Notification
{
    public int Id { get; set; }

    /// <summary>Username of the recipient, or "Admin" for moderation alerts.</summary>
    public string RecipientName { get; set; } = "";

    public string Message { get; set; } = "";

    /// <summary>Frontend route to open when clicking the notification.</summary>
    public string Link { get; set; } = "";

    public bool IsRead { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
