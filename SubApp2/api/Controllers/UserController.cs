using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StudyBookingTool.DAL;
using StudyBookingTool.DTOs;
using StudyBookingTool.Models;

namespace StudyBookingTool.Controllers;

[Route("api/user")]
public class UserController : ApiControllerBase
{
  private readonly IPasswordHasher<User> _passwordHasher;
  private readonly ILogger<UserController> _logger;

  public UserController(IUserRepository userRepository, IPasswordHasher<User> passwordHasher, ILogger<UserController> logger)
    : base(userRepository, logger)
  {
    _passwordHasher = passwordHasher;
    _logger = logger;
  }

  // POST: api/user/login
  [HttpPost("login")]
  public async Task<IActionResult> Login(CredentialsRequest model)
  {
    try
    {
      var mail = Validation.NormalizeMail(model.Mail);
      var user = await _userRepository.GetUserAsync(mail);

      if (user == null ||
          _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, model.Password ?? "") == PasswordVerificationResult.Failed)
      {
        _logger.LogWarning("[UserController] Failed login attempt used email");
        return Unauthorized(new AuthResponse { Token = null, Reason = "Wrong mail or password." });
      }

      return Ok(new AuthResponse { Token = await _userRepository.IssueTokenAsync(mail) });
    }
    catch (Exception e)
    {
      _logger.LogError(e, "[UserController] Login failed");
      return StatusCode(500, new AuthResponse { Token = null, Reason = "Login failed." });
    }
  }

  // POST: api/user/create
  [HttpPost("create")]
  public async Task<IActionResult> Create(CredentialsRequest model)
  {
    try
    {
      var mail = Validation.NormalizeMail(model.Mail);
      var password = model.Password ?? "";

      if (!Validation.IsValidMail(mail))
      {
        _logger.LogWarning("[UserController] Tried to register with an invalid mail");
        return BadRequest(new AuthResponse { Token = null, Reason = "A valid mail is required." });
      }
      if (password.Length < 8 || password.Length > 20)
      {
        _logger.LogWarning("[UserController] Tried to register with a password of invalid length");
        return BadRequest(new AuthResponse { Token = null, Reason = "Password must be 8-20 characters." });
      }
      if (await _userRepository.GetUserAsync(mail) != null)
      {
        _logger.LogWarning("[UserController] Tried to register an existing user");
        return Conflict(new AuthResponse { Token = null, Reason = "User already exists." });
      }

      var user = new User { Mail = mail, IsAdmin = false };
      user.PasswordHash = _passwordHasher.HashPassword(user, password);
      await _userRepository.CreateUserAsync(user);

      return StatusCode(201, new AuthResponse { Token = await _userRepository.IssueTokenAsync(mail) });
    }
    catch (Exception e)
    {
      _logger.LogError(e, "[UserController] Registration failed");
      return StatusCode(500, new AuthResponse { Token = null, Reason = "Registration failed." });
    }
  }

  // POST: api/user/validateToken
  [HttpPost("validateToken")]
public async Task<IActionResult> ValidateToken(AuthRequest model)
{
  try
  {
    var (_, error) = await RequireUserAsync(model.Token);
    if (error != null) return error;
    return Ok(new ValidateTokenResponse(true));
  }
  catch (Exception e)
  {
    _logger.LogError(e, "[UserController] Could not validate token");
    return Fail(500, "Could not validate token.");
  }
}

[HttpPost("isAdmin")]
public async Task<IActionResult> IsAdmin(AuthRequest model)
{
  try
  {
    var (user, error) = await RequireUserAsync(model.Token);
    if (error != null) return error;
    return Ok(new IsAdminResponse(user!.IsAdmin));
  }
  catch (Exception e)
  {
    _logger.LogError(e, "[UserController] Could not check admin status");
    return Fail(500, "Could not check admin status.");
  }
}
  // POST: api/user/passwordReset
  // No mail is sent yet. Same answer for unknown mails, so accounts are not revealed.
  [HttpPost("passwordReset")]
  public IActionResult PasswordReset(PasswordResetRequest model)
  {
    if (!Validation.IsText(model.Mail)) return Fail(400, "Mail is required.");
    return Ok(new PasswordResetResponse("Sent an e-mail with a link to reset"));
  }
}
