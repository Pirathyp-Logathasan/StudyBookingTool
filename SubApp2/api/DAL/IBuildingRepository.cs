using StudyBookingTool.Models;

namespace StudyBookingTool.DAL;

public interface IBuildingRepository
{
  Task<List<Building>> GetAllBuildingsAsync();
  Task<Building?> GetBuildingByIdAsync(string id);
  Task CreateBuildingAsync(Building building);
  Task UpdateBuildingAsync(Building building);
  Task DeleteBuildingAsync(Building building);

  // True if any room belongs to the building
  Task<bool> HasRoomsAsync(string id);
}
