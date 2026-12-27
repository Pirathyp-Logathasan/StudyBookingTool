using Microsoft.EntityFrameworkCore;
using StudyBookingTool.Models;

namespace StudyBookingTool.DAL;

public class RoomRepository : IRoomRepository
{
  private readonly StudyDbContext _db;

  public RoomRepository (StudyDbContext db)
  {
    _db = db;
  }
  //Retrieve a room by its Id.
  public async Task<Room?> GetRoomByIdAsync (int roomId)
  {
    return await _db.Rooms
    .FirstOrDefaultAsync(room => room.RoomId == roomId);
  }

  // Retrieve rooms belonging to the selected area.
  // If no area is selected, retrieve all rooms. 
  public async Task <List <Room>> GetRoomsForAreaAsync(string? area)
  {
    return await _db.Rooms
    .Where(room => string.IsNullOrEmpty(area) || room.Area == area)
    .ToListAsync();
  }

  // Retrieve buildings with rooms in the selected area.
  // If no area is selected, retrieve all buildings. 
  public async Task <List<Building>> GetBuildingsAsync(string? area)
  {
    return await _db.Buildings
    .Where(Building => 
      string.IsNullOrEmpty(area) ||
      _db.Rooms.Any(room => room.BuildingId == Building.Id && room.Area == area))
      .OrderBy(Building => Building.Name)
      .ToListAsync();
  }

  public async Task <List<StudyBookingTool.Models.Attribute>> GetAllAttributesAsync ()
  {
    return await _db.Attributes.ToListAsync();
  }

  //Retrive all available areas.
  public async Task <List<string>> GetAllAreasAsync()
  {
    return await _db.Rooms
    .Where(room => room.Area !=null)
    .Select(room => room.Area!)
    .Distinct()
    .OrderBy(area => area)
    .ToListAsync();
  }

  // Retrive rooms matching the search criteria. 
  public async Task <List<Room>> GetMatchingRoomsAsync(
    string? area,
    int? buildingId, 
    string? roomNumber,
    int capacity,
    List <int>? attributeIds) // List of selected attribute by IDs 
  {
    return await _db.Rooms
    .Where(room =>
    (string.IsNullOrEmpty(area) || room.Area == area) &&
    (buildingId == null || room.BuildingId == buildingId) &&
    (string.IsNullOrEmpty(roomNumber) || room.RoomNumber == roomNumber) &&
    (capacity <=0 || room.Capacity >=capacity) &&
    // If no attributes are selected, ignore the attribute filter. 
    // If not, return rooms that contain all selected attributes. 
    (attributeIds == null || !attributeIds.Any() || 
    attributeIds.All(aId => room.Attributes.Any(a => a.Id == aId))
      )
    )
    .Include(room => room.Attributes)
    .ToListAsync();
  }

  // Retrive room IDs with overlapping reservations.
  public async Task <List<int>> GetBookedIdsAsync(
    DateTime date, 
    int startMinutes,
    int endMinutes,
    int? reservationId)
  {
    return await _db.Reservations
    .Where(reservation =>
    reservation.ReservationDate == date &&
    reservation.Id != reservationId &&
    reservation.StartTime < endMinutes && 
    reservation.EndTime > startMinutes)
    .Select(reservation => reservation.RoomId)
      .Distinct()
      .ToListAsync();
    }


  // Saves a new room and links it to the attributes with the given ids. 
  public async Task AddRoomAsync (Room room, List<int> attributeIds)
  {
    // Retrieves the attributes from the db based on the provided IDs.
    var attributes = await _db.Attributes
    .Where(attribute => attributeIds.Contains(attribute.Id))
    .ToListAsync();

    // Assigns the selected attributes to the room. 
    room.Attributes = attributes;

    // Adds the room and saves the changes to the db.
    _db.Rooms.Add(room);
    await _db.SaveChangesAsync();
  }

  /*------Edit Room------*/

  // Retrive a room together with its attributes
  public async Task<Room?> GetRoomWithAttributesAsync(int roomId)
  {
    return await _db.Rooms
    .Include(room => room.Attributes)
    .FirstOrDefaultAsync(room => room.RoomId == roomId);
  }

  // True if a room with this number already exists in the building. 
  // If excludeRoomId is given, that room is ignored (used when editing).

  public async Task <bool> RoomNumberExistsAsync (int buildingId, string roomNumber, int? excludeRoomId = null)
  {
    return await _db.Rooms.AnyAsync 
    (room => room.RoomNumber == roomNumber &&
    room.BuildingId == buildingId && (excludeRoomId == null || room.RoomId != excludeRoomId));
  }


  // Saves changes to an existing room and replaces its attributes.
   public async Task UpdateRoomAsync(Room room, List<int> attributeIds)
  {
    var attributes = await _db.Attributes
    .Where(attribute => attributeIds.Contains(attribute.Id))
    .ToListAsync();

    // Remove the old links, then add the selected attributes. 
    room.Attributes.Clear();
    foreach(var attribute in attributes)
    {
      room.Attributes.Add(attribute);
    }
    await _db.SaveChangesAsync();
    
  }

  /*-----------Delete Room----------*/
  // Retrieve a room together with its building and attributes
  public async Task <Room?>GetRoomWithAllDetailAsync (int roomId)
  {
    return await _db.Rooms
    .Include(room => room.Attributes)
    .Include(room => room.Building)
    .FirstOrDefaultAsync(room => room.RoomId == roomId);
  }

  // Counts the reservations linked to a room, so the admin can see how many
  // reservations will also be deleted.  


  public async Task <int> CountReservationsForRoomAsync (int roomId)
  {
    return await _db.Reservations
    .CountAsync(reservation => reservation.RoomId == roomId);
  }
  
  // Deletes the room (and its reservations). Return false if the room was not found. 
  public async Task <bool> DeleteRoomAsync(int id)
  {
    var room = await _db.Rooms.FirstOrDefaultAsync(r => r.RoomId == id);

    if (room == null)
    {
      return false;
    }
    _db.Rooms.Remove(room);
    await _db.SaveChangesAsync();
    return true;

    
  }



}
