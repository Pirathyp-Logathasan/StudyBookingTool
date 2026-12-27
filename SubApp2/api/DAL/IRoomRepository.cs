using StudyBookingTool.Models;

namespace StudyBookingTool.DAL;

public interface IRoomRepository
{
  // All rooms with their building and attributes
  Task<List<Room>> GetAllRoomsAsync();

  // One room with its building and attributes (null if it does not exist)
  Task<Room?> GetRoomByIdAsync(string id);

  Task<bool> RoomExistsAsync(string id);

  // Saves a new room. Its Attributes must already be set.
  Task AddRoomAsync(Room room);

  // Saves changes to a tracked room (including its Attributes).
  Task UpdateRoomAsync(Room room);

  // Deletes the room (and its reservations).
  Task DeleteRoomAsync(Room room);

  // Finds the attributes with these descriptions, and creates the ones that are missing.
  Task<List<StudyBookingTool.Models.Attribute>> GetOrCreateAttributesAsync(IEnumerable<string> descriptions);
}
