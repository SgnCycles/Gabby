using System;
using System.ComponentModel.DataAnnotations;

namespace Gabby.Client.Models;

public class UsernameInput
{
  [Required(ErrorMessage = "Username is required")]
  [StringLength(20, ErrorMessage = "Username cannot exceed more than 20 characters")]
  public string Username { get; set; } = "";
}
