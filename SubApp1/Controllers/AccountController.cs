using System.Net.Mail;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using StudyBookingTool.ViewModels;

namespace StudyBookingTool.Controllers;

public class AccountController : Controller
{
  private static readonly string[] AllowedRoles = {"Student", "Admin"};
  private readonly UserManager <IdentityUser> _userManager;
  private readonly SignInManager <IdentityUser> _signInManager;
  private readonly RoleManager <IdentityRole> _roleManager;
  // Provides access to application config settings, which is where the adminCode is 
  private readonly IConfiguration _config; 
  private readonly ILogger<AccountController> _logger;

  public AccountController (UserManager<IdentityUser> userManager, SignInManager<IdentityUser>
  signInManager, RoleManager<IdentityRole> roleManager, IConfiguration config, ILogger<AccountController> logger)
  {
    _userManager = userManager;
    _signInManager = signInManager;
    _roleManager = roleManager;
    _config = config;
    _logger = logger;
  }

  // GET: /Account/Register
  [HttpGet]
  public IActionResult Register () => View(new RegisterViewModel());

  // POST: /Account/Register
  [HttpPost]
  public async Task<IActionResult> Register(RegisterViewModel model)
  {
    try{
      //Only allow known roles
      if (!AllowedRoles.Contains(model.Role))
      {
        ModelState.AddModelError(nameof(model.Role), "Invalid role.");
      }
      // Admin requires the correct code 
      if(model.Role == "Admin")
      {
        var adminCode = _config["AdminRegistration:Code"];
        if(string.IsNullOrEmpty(adminCode) || model.AdminCode != adminCode)
        {
          ModelState.AddModelError(nameof(model.AdminCode), "Invalid admin authorization code.");
          _logger.LogWarning("[AccountController] Registration as Admin was rejected, the admin code was missing or wrong"); 
        }
      }
      if (ModelState.IsValid)
      {
        var user = new IdentityUser {UserName = model.Email, Email = model.Email};
        var result = await _userManager.CreateAsync(user, model.Password);

        if (result.Succeeded)
        {
          //Create the role if it doesn't exist yet
          if(!await _roleManager.RoleExistsAsync(model.Role))
          {
            await _roleManager.CreateAsync(new IdentityRole(model.Role));
          }
          await _userManager.AddToRoleAsync(user, model.Role);
          await _signInManager.SignInAsync(user, isPersistent: false);
          _logger.LogInformation("[AccountController] User {UserId} registered with role {Role}", user.Id, model.Role); 
          return RedirectToAction("Index", "Home"); 
        }

          _logger.LogWarning("[AccountController] Registration was rejected by Identity: {ErrorCodes}", 
          string.Join(", ", result.Errors.Select(error => error.Code))); 

        foreach (var error in result.Errors)
        {
          ModelState.AddModelError(string.Empty, error.Description);
        }
      }
      else{                                                                                               
        _logger.LogWarning("[AccountController] Registration was rejected by validation");           
      } 
      return View(model);
    }
    catch (Exception e)
    {
      _logger.LogError(e,"[AccountController] Account Registration failed at POST method");
      return Problem("Registration was stopped from succeeding");
    }
  }

  // GET: /Account/Login
  [HttpGet]
  public IActionResult Login(string? returnUrl = null)
  {
    try{
      var model = new LoginViewModel {ReturnUrl = returnUrl};
      return View(model);
    }
    catch (Exception e)
    {
      _logger.LogError(e,"[AccountController] Login failed, could not return url");
      return Problem("Failed return view.");
    }
  }

  // POST: /Account/Login
  [HttpPost]
  public async Task<IActionResult> Login(LoginViewModel model)
  {
    try{
      //Default to home page if ReturnUrl is null or empty
      string targetURL = !string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl)
      ? model.ReturnUrl
      : Url.Action("Index", "Home") ?? "~/";

      if (ModelState.IsValid)
      {
        var result = await _signInManager.PasswordSignInAsync(
          model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);

        if (result.Succeeded)
        {
          _logger.LogInformation("[AccountController] A user logged in");
          return Redirect(targetURL);
        }  
        _logger.LogWarning("[AccountController] Login attempt failed, invalid email or password"); 
        ModelState.AddModelError(string.Empty, "Invalid login attempt.");
      }
      return View(model);
    }
    catch (Exception e)
    {
      _logger.LogError(e,"[AccountController] Login failed at POST method");
      return Problem();
    }
  }

  // POST: /Account/Logout
  [HttpPost]
  public async Task<IActionResult> Logout()
  {
    try{
      var userId = _userManager.GetUserId(User); 
      await _signInManager.SignOutAsync();
      _logger.LogInformation("[AccountController] User {UserId} logged out", userId);
      return RedirectToAction("Index", "Home");
    }
    catch (Exception e)
    {
      _logger.LogError(e,"[AccountController] Logout could not be executed");
      return Problem("Logout failed and caught");
    }
  }



  [HttpGet]
  public IActionResult AccessDenied() => View();
  
  
}

