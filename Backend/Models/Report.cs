namespace Backend.Models;

// A user report against a forum thread or reply, sent to Admins.
public class Report
{
    public int Id { get; set; }

    /// <summary>"Thread" or "Reply"</summary>
    public string TargetType { get; set; } = "";

    /// <summary>Id of the reported Thread or Reply.</summary>
    public int TargetId { get; set; }

    public string ReporterName { get; set; } = "";

    public string Reason { get; set; } = "";

    /// <summary>"Pending", "Resolved", or "Dismissed"</summary>
    public string Status { get; set; } = "Pending";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
