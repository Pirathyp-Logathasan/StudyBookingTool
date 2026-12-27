using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StudyBookingTool.Models;
using Attribute = StudyBookingTool.Models.Attribute;

namespace StudyBookingTool.DAL;

public static class DBInit
{
  // Creates the database if it does not exist yet.
  // EnsureCreated does not change an existing database, so columns added later are patched in here.
  public static void EnsureCreated(WebApplication app)
  {
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<StudyDbContext>();
    db.Database.EnsureCreated();

    AddColumnIfMissing(db, "room", "Area", "TEXT NOT NULL DEFAULT ''");
  }

  private static void AddColumnIfMissing(StudyDbContext db, string table, string column, string definition)
  {
    var connection = db.Database.GetDbConnection();
    connection.Open();
    try
    {
      using var check = connection.CreateCommand();
      check.CommandText = $"SELECT COUNT(*) FROM pragma_table_info('{table}') WHERE name = '{column}'";
      if (Convert.ToInt64(check.ExecuteScalar()) > 0) return;

      using var alter = connection.CreateCommand();
      alter.CommandText = $"ALTER TABLE \"{table}\" ADD COLUMN \"{column}\" {definition}";
      alter.ExecuteNonQuery();
    }
    finally
    {
      connection.Close();
    }
  }

  // Adds the same test data as express-mock/server.js, if the database is empty.
  public static void Seed(WebApplication app)
  {
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<StudyDbContext>();
    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

    if (!db.Users.Any())
    {
      var admin = new User { Mail = "admin@subapp2.xyz", IsAdmin = true };
      admin.PasswordHash = hasher.HashPassword(admin, "admin");
      db.Users.Add(admin);
    }

    if (!db.Buildings.Any())
    {
      var building = new Building { Id = "PS", Name = "Pilestredet", Address = "Pilestredet 35" };
      var wheelchair = new Attribute { Id = "wheelchair", Description = "Rullestoltilgjengelig" };
      var tv = new Attribute { Id = "tv", Description = "TV" };
      var printer = new Attribute { Id = "printer", Description = "Printer" };

      db.Buildings.Add(building);
      db.Rooms.AddRange(
        new Room
        {
          Id = "PS180", Name = "PS180 Kult-Rom 1", Description = "Dette er et veldig kult grupperom",
          Floor = "1a", Area = "Pilestredet", Building = building, Attributes = { wheelchair, tv }
        },
        new Room
        {
          Id = "PS181", Name = "PS181 Kult-Rom 2", Description = "Dette er også et veldig kult grupperom",
          Floor = "1a", Area = "Pilestredet", Building = building, Attributes = { wheelchair, printer }
        });
    }

    db.SaveChanges();
  }
}
