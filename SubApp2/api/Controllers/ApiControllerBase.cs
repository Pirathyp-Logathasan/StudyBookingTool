using Microsoft.AspNetCore.Mvc;
using StudyBookingTool.DAL;
using StudyBookingTool.DTOs;
using StudyBookingTool.Models;

namespace StudyBookingTool.Controllers;

/*
  Shared helpers for the API controllers.

  Auth works like in types.ts: the client sends { token } in the request body,
  and every error is answered with { reason: "..." }.
*/
[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
  protected readonly IUserRepository _userRepository;
  private readonly ILogger _logger;

  protected ApiControllerBase(IUserRepository userRepository, ILogger logger)
  {
    _userRepository = userRepository;
    _logger = logger;
  }
  protected ObjectResult Fail(int statusCode, string reason)
{
  return StatusCode(statusCode, new ApiError(reason));
}

  protected async Task<(User? user, IActionResult? error)> RequireUserAsync(string? token)
  {
    var user = await _userRepository.GetUserByTokenAsync(token ?? string.Empty);
    if (user == null)
    {
      _logger.LogWarning("[ApiControllerBase] Request rejected, the token was invalid or expired");
      return (null, Fail(StatusCodes.Status401Unauthorized, "Invalid token."));
    }
    return (user, null);
  }

  protected async Task<(User? user, IActionResult? error)> RequireAdminAsync(string? token)
  {
    var (user, error) = await RequireUserAsync(token);
    if (error != null) return (null, error);
    if (!user!.IsAdmin)
    {
      _logger.LogWarning("[ApiControllerBase] Admin access was denied to a user that is not an admin");
      return (null, Fail(StatusCodes.Status403Forbidden, "Admin only."));
    }
    return (user, null);
  }
}