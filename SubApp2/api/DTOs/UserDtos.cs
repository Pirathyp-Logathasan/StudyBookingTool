using System.Text.Json.Serialization;

namespace StudyBookingTool.DTOs;

/// POST /api/user/login and /api/user/create
public class CredentialsRequest
{
  public string Mail { get; set; } = string.Empty;
  public string Password { get; set; } = string.Empty;
}

/// Token is null on failure (with a reason).
public class AuthResponse
{
  public string? Token { get; set; }

  [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
  public string? Reason { get; set; }
}

public record ValidateTokenResponse(bool Valid);

public record IsAdminResponse(bool IsAdmin);

public class PasswordResetRequest
{
  public string? Mail { get; set; }
}

public record PasswordResetResponse(string Response);
