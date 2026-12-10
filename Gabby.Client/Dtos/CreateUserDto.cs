using System.ComponentModel.DataAnnotations;
namespace Gabby.Client.Dtos;

public record class CreateUserDto
{
    [Required]
    [StringLength(20)]
    public string Username { get; set; } = "";
};