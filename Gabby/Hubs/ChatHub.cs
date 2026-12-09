using Gabby.Client.Models;
using Gabby.Components;
using Gabby.Data;
using Microsoft.AspNetCore.SignalR;

namespace Gabby.Hubs;

public class ChatHub : Hub
{
    private readonly ChatMessageContext _context;

    public ChatHub(ChatMessageContext context)
    {
        _context = context;
    }
    public async Task SendMessage(string user, string message)
    {
        var newMessage = new UserMessage
        {
            Username = user,
            Message = message,
            TimeSent = DateTime.Now
        };

        _context.UserMessages.Add(newMessage);
        await _context.SaveChangesAsync();

        await Clients.All.SendAsync("ReceiveMessage", user, message);
    }

}