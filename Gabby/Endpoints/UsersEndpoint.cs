using Gabby.Client.Dtos;
using Gabby.Client.Models;
using Gabby.Data;
using Microsoft.EntityFrameworkCore;

namespace Gabby.Endpoints;

public static class UsersEndpoint
{

  public static void MapUsersEndpoint(this WebApplication app)
  {
      var group = app.MapGroup("/users");

      group.MapGet("/", async (ChatMessageContext dbContext) =>
          await dbContext.Users
          .Select(user => new UserDto(
                  user.Id,
                  user.Username
          ))
          .AsNoTracking()
          .ToListAsync()
      );

      group.MapPost("/", async (CreateUserDto newUser, ChatMessageContext dbContext) =>
        {
          User user = new()
          {
            Username = newUser.Username
          };

          dbContext.Users.Add(user);
          await dbContext.SaveChangesAsync();

          return Results.Created($"/users/{user.Id}", new UserDto(user.Id, user.Username));
        }
      );

      group.MapDelete("/", async (int UserId, ChatMessageContext dbContext) =>
      {
        await dbContext.Users.Where(user => user.Id == UserId).ExecuteDeleteAsync();
        return Results.NoContent();
      });
  }
}