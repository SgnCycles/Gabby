using Microsoft.EntityFrameworkCore;
using Gabby.Client.Models;

namespace Gabby.Data;

public class ChatMessageContext(DbContextOptions<ChatMessageContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<UserMessage> UserMessages => Set<UserMessage>();
}