using System;
using Microsoft.EntityFrameworkCore;
using Gabby.Client.Models;

namespace Gabby.Data;

public class ChatMessageContext(DbContextOptions<ChatMessageContext> options) : DbContext(options)
{
  public DbSet<UserMessage> UserMessages => Set<UserMessage>();
}