using System.ComponentModel.DataAnnotations;

namespace StudyBookingTool.ViewModels;

public class LoginViewModel
{
  
  [Required]
  [EmailAddress]
  public string Email { get; set; } = string.Empty;

[Required]
[DataType(DataType.Password)]
public string Password { get; set; } = string.Empty;

[Display(Name = "Remember me?")]
public bool RememberMe { get; set; }

// Strongly-typed ReturnURL property
public string? ReturnUrl { get; set; }

}
