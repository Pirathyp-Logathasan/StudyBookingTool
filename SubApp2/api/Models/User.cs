namespace StudyBookingTool.Models;

public class User
{
  public string Mail { get; set; } = string.Empty; // Primary key, always stored lowercase
  public string PasswordHash { get; set; } = string.Empty;
  public bool IsAdmin { get; set; }
}

// A login token. Sent by the client in the request body as "token".
public class AuthToken
{
  public string Token { get; set; } = string.Empty;
  public string Mail { get; set; } = string.Empty;
  public DateTime ValidTo { get; set; }
}
