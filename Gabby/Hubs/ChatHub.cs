using Gabby.Client.Models;
using Gabby.Client.Dtos;
using Gabby.Data;
using Microsoft.AspNetCore.SignalR;

namespace Gabby.Hubs;

public class ChatHub : Hub
{
    private readonly ChatMessageContext dbContext;

    public ChatHub(ChatMessageContext context)
    {
        dbContext = context;
    }
    public async Task SendMessage(UserDto user, string message)
    {
        var newMessage = new UserMessage
        {
            UserId = user.Id,
            Message = message,
            TimeSent = DateTime.Now
        };

        dbContext.UserMessages.Add(newMessage);
        await dbContext.SaveChangesAsync();

        await Clients.All.SendAsync("ReceiveMessage", user, message);
    }
}