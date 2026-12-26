using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Backend.Controllers;

// FR13: the open line between the backend and the browser of every logged-in user, which lets the backend send something
// without being asked first, and which is empty because sending and saving messages is up to MessageController
[Authorize]
public class ChatHub : Hub
{
}
