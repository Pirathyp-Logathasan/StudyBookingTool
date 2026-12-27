using Microsoft.EntityFrameworkCore;
using StudyBookingTool.Models;
using Attribute = StudyBookingTool.Models.Attribute;

namespace StudyBookingTool.DAL;

public class RoomRepository : IRoomRepository
{
  private readonly StudyDbContext _db;

  public RoomRepository(StudyDbContext db)
  {
    _db = db;
  }

  public async Task<List<Room>> GetAllRoomsAsync()
  {
    return await _db.Rooms
      .Include(room => room.Attributes)
      .Include(room => room.Building)
      .OrderBy(room => room.Id)
      .ToListAsync();
  }

  public async Task<Room?> GetRoomByIdAsync(string id)
  {
    return await _db.Rooms
      .Include(room => room.Attributes)
      .Include(room => room.Building)
      .FirstOrDefaultAsync(room => room.Id == id);
  }

  public async Task<bool> RoomExistsAsync(string id)
  {
    return await _db.Rooms.AnyAsync(room => room.Id == id);
  }

  public async Task AddRoomAsync(Room room)
  {
    _db.Rooms.Add(room);
    await _db.SaveChangesAsync();
  }

  // The room is tracked (loaded by GetRoomByIdAsync), so saving picks up the changes.
  public async Task UpdateRoomAsync(Room room)
  {
    await _db.SaveChangesAsync();
  }

  public async Task DeleteRoomAsync(Room room)
  {
    _db.Rooms.Remove(room);
    await _db.SaveChangesAsync();
  }

  public async Task<List<Attribute>> GetOrCreateAttributesAsync(IEnumerable<string> descriptions)
  {
    var wanted = descriptions
      .Select(d => d.Trim())
      .Where(d => d != "")
      .DistinctBy(d => d.ToLower())
      .ToList();
    var wantedLower = wanted.Select(d => d.ToLower()).ToList();

    var existing = await _db.Attributes
      .Where(a => a.Description != null && wantedLower.Contains(a.Description.ToLower()))
      .ToListAsync();

    var result = new List<Attribute>();
    foreach (var description in wanted)
    {
      var attribute = existing.FirstOrDefault(a => string.Equals(a.Description, description, StringComparison.OrdinalIgnoreCase));
      if (attribute == null)
      {
        // Saved together with the room
        attribute = new Attribute { Id = Guid.NewGuid().ToString(), Description = description };
        _db.Attributes.Add(attribute);
      }
      result.Add(attribute);
    }
    return result;
  }
}
