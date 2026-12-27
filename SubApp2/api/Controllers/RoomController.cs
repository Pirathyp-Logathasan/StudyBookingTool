using Microsoft.AspNetCore.Mvc;
using StudyBookingTool.DAL;
using StudyBookingTool.DTOs;
using StudyBookingTool.Models;

namespace StudyBookingTool.Controllers;

[Route("api/room")]
public class RoomController : ApiControllerBase
{
  private readonly IRoomRepository _roomRepository;
  private readonly IBuildingRepository _buildingRepository;
  private readonly IAttributeRepository _attributeRepository;
  private readonly ILogger<RoomController> _logger;

  public RoomController(
    IUserRepository userRepository,
    IRoomRepository roomRepository,
    IBuildingRepository buildingRepository,
    IAttributeRepository attributeRepository,
    ILogger<RoomController> logger) : base(userRepository, logger)
  {
    _roomRepository = roomRepository;
    _buildingRepository = buildingRepository;
    _attributeRepository = attributeRepository;
    _logger = logger;
  }

  // GET: api/room/list
  [HttpGet("list")]
  public async Task<IActionResult> List()
  {
    try
    {
      var rooms = await _roomRepository.GetAllRoomsAsync();
      return Ok(rooms.Select(ToDto));
    }
    catch (Exception e)
    {
      _logger.LogError(e, "[RoomController] Error when retrieving rooms.");
      return Fail(500, "An error occurred while retrieving rooms.");
    }
  }

  // GET: api/room/attributes
  // The description of every attribute, sorted.
  [HttpGet("attributes")]
  public async Task<IActionResult> Attributes()
  {
    try
    {
      var attributes = await _attributeRepository.GetAllAttributesAsync();
      return Ok(attributes
        .Select(attribute => attribute.Description ?? string.Empty)
        .Where(Validation.IsText)
        .Order());
    }
    catch (Exception e)
    {
      _logger.LogError(e, "[RoomController] Error while retrieving attributes.");
      return Fail(500, "Could not retrieve attributes.");
    }
  }

  // POST: api/room/query
  // Every word in the query must match somewhere on the room. Empty query returns all rooms.
  [HttpPost("query")]
  public async Task<IActionResult> Query(QueryRequest model)
  {
    if (model.Query == null) return Fail(400, "Query must be text.");

    try
    {
      var words = model.Query.ToLowerInvariant().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
      var rooms = await _roomRepository.GetAllRoomsAsync();

      var matches = rooms.Where(room =>
      {
        var text = string.Join(" ", new[] { room.Id, room.Name, room.Description, room.Floor, room.Area, room.Building?.Name ?? "" }
          .Concat(room.Attributes.Select(a => a.Description ?? ""))).ToLowerInvariant();
        return words.All(text.Contains);
      });

      return Ok(matches.Select(ToDto));
    }
    catch (Exception e)
    {
      _logger.LogError(e, "[RoomController] Error searching for rooms.");
      return Fail(500, "Could not search for rooms.");
    }
  }

  // POST: api/room/create
  [HttpPost("create")]
  public async Task<IActionResult> Create(CreateRoomRequest model)
  {
    try
    {
      var (_, authError) = await RequireAdminAsync(model.Token);
      if (authError != null) return authError;

      var input = model.Room;
      if (input == null || !Validation.IsText(input.Id)) {
        _logger.LogWarning("[RoomController] A room was posted without an id");
        return Fail(400, "Room id is required.");
      }
      var id = input.Id.Trim();
      var error = await RoomErrorAsync(input.Name, input.Floor, input.Attributes, input.BuildingId);
      if (error != null)
      {
        _logger.LogWarning("[RoomController] Invalid room on create: {Error}", error);
        return Fail(400, error);
      }

      if (await _roomRepository.RoomExistsAsync(id))
      {
        _logger.LogWarning("[RoomController] A room with this id already exists: {Id}", id);
        return Fail(409, "A room with this id already exists.");
      }

      var room = new Room
      {
        Id = id,
        Name = input.Name.Trim(),
        Description = input.Description ?? string.Empty,
        Floor = input.Floor.Trim(),
        Area = input.Area?.Trim() ?? string.Empty,
        BuildingId = input.BuildingId,
        Attributes = await _roomRepository.GetOrCreateAttributesAsync(input.Attributes)
      };
      await _roomRepository.AddRoomAsync(room);
      _logger.LogInformation("Room {Id} was created", room.Id);

      return StatusCode(201, ToDto(room));
    }
    catch (Exception e)
    {
      _logger.LogError(e, "[RoomController] Error while creating room.");
      return Fail(500, "Could not create room.");
    }
  }

  // POST: api/room/update
  [HttpPost("update")]
  public async Task<IActionResult> Update(UpdateRoomRequest model)
  {
    try
    {
      var (_, authError) = await RequireAdminAsync(model.Token);
      if (authError != null) return authError;

      var room = await _roomRepository.GetRoomByIdAsync(model.Id);
      if (room == null)
      {
        _logger.LogWarning("[RoomController] Room with this id was not found: {Id}", model.Id);
        return Fail(404, "Room not found.");
      }

      // Missing fields keep their current value
      var patch = model.Room ?? new RoomPatchDto();
      var name = patch.Name ?? room.Name;
      var description = patch.Description ?? room.Description;
      var floor = patch.Floor ?? room.Floor;
      var buildingId = patch.BuildingId ?? room.BuildingId;
      var attributes = patch.Attributes ?? room.Attributes.Select(a => a.Description ?? "").ToList();

      var error = await RoomErrorAsync(name, floor, attributes, buildingId);
      if (error != null)
      {
        _logger.LogWarning("[RoomController] Invalid room on update: {Error}", error);
        return Fail(400, error);
      }

      room.Name = name.Trim();
      room.Description = description;
      room.Floor = floor.Trim();
      room.Area = (patch.Area ?? room.Area).Trim();
      room.BuildingId = buildingId;
      if (patch.Attributes != null)
      {
        var newAttributes = await _roomRepository.GetOrCreateAttributesAsync(patch.Attributes);
        room.Attributes.Clear();
        foreach (var attribute in newAttributes) room.Attributes.Add(attribute);
      }

      await _roomRepository.UpdateRoomAsync(room);
      _logger.LogInformation("Room {Id} was updated.", room.Id);
      return Ok(ToDto(room));
    }
    catch (Exception e)
    {
      _logger.LogError(e, "[RoomController] Error while updating room {Id}", model.Id);
      return Fail(500, "Could not update room.");
    }
  }

  // POST: api/room/delete
  // Deleting a room also deletes its reservations.
  [HttpPost("delete")]
  public async Task<IActionResult> Delete(IdRequest model)
  {
    try
    { 
      var (_, authError) = await RequireAdminAsync(model.Token);
      if (authError != null) return authError;
      
      var room = await _roomRepository.GetRoomByIdAsync(model.Id);
      if (room == null) {
        _logger.LogWarning("[RoomController] No room to delete with this id: {Id}", model.Id);
        return Fail(404, "Room not found.");
      }
      await _roomRepository.DeleteRoomAsync(room);
      _logger.LogInformation("Room {Id} was deleted", model.Id);
      return NoContent();
    }
    catch (Exception e)
    {
      _logger.LogError(e, "[RoomController] Error deleting room {Id}.", model.Id);
      return Fail(500, "Could not delete room.");
    }
  }

  // ---------- Helpers ----------

  // Returns an error message, or null when the room is valid.
  private async Task<string?> RoomErrorAsync(string? name, string? floor, List<string>? attributes, string? buildingId)
  {
    if (!Validation.IsText(name)) return "Room name is required.";
    if (name!.Trim().Length > Validation.MaxTextLength) return $"Room name can not be longer than {Validation.MaxTextLength} characters.";
    if (!Validation.IsText(floor)) return "Floor is required.";
    if (floor!.Trim().Length > Validation.MaxTextLength) return $"Floor can not be longer than {Validation.MaxTextLength} characters.";
    if (attributes == null || !attributes.All(Validation.IsText)) return "Attributes must be a list of text.";
    if (buildingId == null || await _buildingRepository.GetBuildingByIdAsync(buildingId) == null) return "Building not found.";
    return null;
  }

  private static RoomDto ToDto(Room room) => new()
  {
    Id = room.Id,
    Name = room.Name,
    Description = room.Description,
    Floor = room.Floor,
    Area = room.Area,
    BuildingId = room.BuildingId,
    Attributes = room.Attributes.Select(a => a.Description ?? string.Empty).Order().ToList()
  };
}
