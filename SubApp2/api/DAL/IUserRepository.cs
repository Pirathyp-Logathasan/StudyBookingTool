using StudyBookingTool.Models;

namespace StudyBookingTool.DAL;

public interface IUserRepository
{
  // Get a user by mail (null if it does not exist)
  Task<User?> GetUserAsync(string mail);

  // Save a new user
  Task CreateUserAsync(User user);

  // Create and save a new login token for the user
  Task<string> IssueTokenAsync(string mail);

  // The user a token belongs to, or null if the token is unknown or expired
  Task<User?> GetUserByTokenAsync(string token);
}
