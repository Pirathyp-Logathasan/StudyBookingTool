using Microsoft.EntityFrameworkCore;
using StudyBookingTool.Models;

namespace StudyBookingTool.DAL;

public class UserRepository : IUserRepository
{
  private static readonly TimeSpan TokenLifetime = TimeSpan.FromHours(24);
  private readonly StudyDbContext _db;

  public UserRepository(StudyDbContext db)
  {
    _db = db;
  }

  public async Task<User?> GetUserAsync(string mail)
  {
    return await _db.Users.FirstOrDefaultAsync(user => user.Mail == mail);
  }

  public async Task CreateUserAsync(User user)
  {
    _db.Users.Add(user);
    await _db.SaveChangesAsync();
  }

  public async Task<string> IssueTokenAsync(string mail)
  {
    var token = new AuthToken
    {
      Token = Guid.NewGuid().ToString(),
      Mail = mail,
      ValidTo = DateTime.UtcNow.Add(TokenLifetime)
    };
    _db.Tokens.Add(token);
    await _db.SaveChangesAsync();
    return token.Token;
  }

  public async Task<User?> GetUserByTokenAsync(string token)
  {
    if (string.IsNullOrEmpty(token)) return null;

    var now = DateTime.UtcNow;
    var mail = await _db.Tokens
      .Where(t => t.Token == token && t.ValidTo >= now)
      .Select(t => t.Mail)
      .FirstOrDefaultAsync();

    return mail == null ? null : await GetUserAsync(mail);
  }
}
