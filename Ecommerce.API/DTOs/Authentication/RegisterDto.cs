using System.ComponentModel.DataAnnotations;

namespace Ecommerce.API.DTOs.Authentication;

public class RegisterDto
{
  [Required]
  [StringLength(100)]
  public string Name { get; set; } = string.Empty;

  [Required]
  [EmailAddress]
  [StringLength(256)]
  public string Email { get; set; } = string.Empty;

  [Required]
  [MinLength(8)]
  public string Password { get; set; } = string.Empty;

  [Required]
  [Compare("Password")]
  public string ConfirmPassword { get; set; } = string.Empty;
}
