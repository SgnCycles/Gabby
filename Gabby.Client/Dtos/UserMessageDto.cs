namespace Gabby.Client.Dtos;

public record UserMessageDto(int Id, string? Username, string? Message, DateTime TimeSent);
