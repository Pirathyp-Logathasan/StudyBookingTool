using Microsoft.EntityFrameworkCore;
using StudyBookingTool.Models;

namespace StudyBookingTool.DAL;

public class BuildingRepository : IBuildingRepository
{
  private readonly StudyDbContext _db;

  public BuildingRepository(StudyDbContext db)
  {
    _db = db;
  }

  public async Task<List<Building>> GetAllBuildingsAsync()
  {
    return await _db.Buildings.OrderBy(building => building.Name).ToListAsync();
  }

  public async Task<Building?> GetBuildingByIdAsync(string id)
  {
    return await _db.Buildings.FirstOrDefaultAsync(building => building.Id == id);
  }

  public async Task CreateBuildingAsync(Building building)
  {
    _db.Buildings.Add(building);
    await _db.SaveChangesAsync();
  }

  public async Task UpdateBuildingAsync(Building building)
  {
    _db.Buildings.Update(building);
    await _db.SaveChangesAsync();
  }

  public async Task DeleteBuildingAsync(Building building)
  {
    _db.Buildings.Remove(building);
    await _db.SaveChangesAsync();
  }

  public async Task<bool> HasRoomsAsync(string id)
  {
    return await _db.Rooms.AnyAsync(room => room.BuildingId == id);
  }
}
