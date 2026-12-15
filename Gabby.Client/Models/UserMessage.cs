namespace Gabby.Client.Models;

public class UserMessage
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
    public string? Message { get; set; }
    public bool CurrentUser { get; set; }
    public DateTime TimeSent { get; set; }
}