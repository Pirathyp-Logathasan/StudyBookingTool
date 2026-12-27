
using StudyBookingTool.Models;

namespace StudyBookingTool.DAL;

public interface IRoomRepository
{

  Task<Room?> GetRoomByIdAsync(int roomId);

  //Retrive rooms 
  Task <List<Room>> GetRoomsForAreaAsync(string? area);

  //Retrive buildings
  Task<List<Building>> GetBuildingsAsync(string? area);

  //Retrive all available areas
  Task <List<string>> GetAllAreasAsync();

  // Search for rooms matching the search criteria
  Task<List<Room>> GetMatchingRoomsAsync(
    string? area,
    int? buildingId, 
    string? roomNumber,
    int capacity,
    List <int>? attributeIds
    );

  // Retrive room IDs with overlapping reservatioins
  Task<List<int>> GetBookedIdsAsync(
    DateTime date, 
    int startMinutes,
    int endMinutes,
    int? reservationId);

  // Retrive all attributes belonging to room.
  Task<List<StudyBookingTool.Models.Attribute>> GetAllAttributesAsync ();

  // Saves a new room and links it to the attributes with the given ids. 
  Task AddRoomAsync (Room room, List<int> attributeIds);

  /*-----------Edit Room --------*/

  // Retrive a room together with its attributes
  Task <Room?> GetRoomWithAttributesAsync(int roomId);

  // True if a room with this number already exists in the building. 
  // If excludeRoomId is given, that room is ignored (used when editing).

  Task <bool> RoomNumberExistsAsync (int buildingId, string roomNumber, int? excludeRoomId = null);
  
  // Saves changes to an existing room and replaces its attributes.
  Task UpdateRoomAsync(Room room, List<int> attributeIds);


  /*----- Delete Room---*/

  
  // Retrieve a room together with its building and attributes
  Task <Room?>GetRoomWithAllDetailAsync (int roomId);

  // Counts the reservations linked to a room, so the admin can see how many
  // reservations will also be deleted.  

  Task <int> CountReservationsForRoomAsync (int roomId);
  
  // Deletes the room (and its reservations).
  Task <bool> DeleteRoomAsync(int id);


}
