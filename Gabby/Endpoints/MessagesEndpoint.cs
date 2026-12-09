using Gabby.Data;
using Microsoft.EntityFrameworkCore;
using Gabby.Client.Dtos;

namespace Gabby.Endpoints;

public static class MessagesEndpoint
{
  public static void MapMessagesEndpoint(this WebApplication app)
  {
    var group = app.MapGroup("/messages");

    group.MapGet("/", async (ChatMessageContext dbContext) =>
        await dbContext.UserMessages
        .Select(message => new UserMessageDto(
                message.Id,
                message.Username,
                message.Message,
                message.TimeSent
        ))
        .AsNoTracking()
        .ToListAsync()
    );

    //delete user messages
    group.MapDelete("/", async (string Username, ChatMessageContext dbContext) =>
    {
     await dbContext.UserMessages.Where(message => message.Username == Username).ExecuteDeleteAsync();
     return Results.NoContent(); 
    });
  }
}