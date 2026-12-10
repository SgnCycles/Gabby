namespace Gabby.Client.Dtos;
public record UserMessageDto(int Id, UserDto UserDto, string? Message, DateTime TimeSent);