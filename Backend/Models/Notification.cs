using Microsoft.EntityFrameworkCore;

namespace Backend.Models;

// one notification for one user, which is kept after it is read, so that it still shows in their list
public class Notification
{
    // the preset texts, one for each type of notification, where {actor} becomes the name of the user who caused it, {pet}
    // becomes the pet's name, and {donor} and {amount} come from the donation, {city} comes from the lost and found post, and where new ones must only be added at the end, since saved notifications
    // remember their text by its position in this array
    public static readonly string[] Descriptions =
    [
        "{actor} replied to your thread.",
        "You received an application for {pet}! Click to review.",
        "Your application for {pet} was approved! Contact the owner now!",
        "Thank you for supporting the cause! Your donation has been received by {pet}.",
        "{donor} has donated {amount} for {pet}!",
        "Your fundraiser goal for {pet} has been met!",
        "The fundraiser for {pet} met its goal! Thank you for your contribution.",
        "{pet} is available again! Apply now!",
        "{pet}, one of your favourites, has been adopted!",
        "{actor} liked {pet}!",
        "{pet} is missing in {city}! Please keep an eye out.",
        "{pet} from {city} has been found! Thank you for looking out.",
        "Your fundraiser was approved!",
        "Your fundraiser was rejected.",
    ];

    public int Id { get; set; }

    // the user who receives the notification
    public int RecipientId { get; set; }
    public User Recipient { get; set; } = null!;

    // the user who caused the notification, such as whoever replied to a thread, whose picture is shown next to it, and
    // which is empty when it was a guest or when that user has deleted their account
    public int? ActorId { get; set; }
    [DeleteBehavior(DeleteBehavior.SetNull)]
    public User? Actor { get; set; }

    // what the notification is about, where at most one of the six is filled in, and where deleting the application, reply,
    // listing, favourite or post deletes the notification too, so that no notification is left about something that is gone
    public int? ApplicationId { get; set; }
    [DeleteBehavior(DeleteBehavior.Cascade)]
    public Application? Application { get; set; }

    public int? ReplyId { get; set; }
    [DeleteBehavior(DeleteBehavior.Cascade)]
    public Reply? Reply { get; set; }

    public int? ListingId { get; set; }
    [DeleteBehavior(DeleteBehavior.Cascade)]
    public Listing? Listing { get; set; }

    public int? FavouriteId { get; set; }
    [DeleteBehavior(DeleteBehavior.Cascade)]
    public Favourite? Favourite { get; set; }

    public int? LostFoundPostId { get; set; }
    [DeleteBehavior(DeleteBehavior.Cascade)]
    public LostFoundPost? LostFoundPost { get; set; }

    public int? DonationId { get; set; } // donations are never deleted, so this one needs no rule
    public Donation? Donation { get; set; }

    public int DescriptionIndex { get; set; } // the position of this notification's text in Descriptions
    public string? Link { get; set; } // the page that clicking the notification opens, such as "/forum/3"
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsRead { get; set; }
}
