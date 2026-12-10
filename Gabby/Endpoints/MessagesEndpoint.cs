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
                  new UserDto(message.UserId, message.User!.Username),
                  message.Message,
                  message.TimeSent
          ))
          .AsNoTracking()
          .ToListAsync()
      );

    group.MapDelete("/", async (int UserId, ChatMessageContext dbContext) =>
      {
        await dbContext.UserMessages.Where(message => message.UserId == UserId).ExecuteDeleteAsync();
        return Results.NoContent();
      });
  }
}