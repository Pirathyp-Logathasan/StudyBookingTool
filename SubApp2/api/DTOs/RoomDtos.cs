namespace StudyBookingTool.DTOs;

/// The Room type the client sees.
public class RoomDto
{
  public string Id { get; set; } = string.Empty;
  public string Name { get; set; } = string.Empty;
  public string Description { get; set; } = string.Empty;
  public string Floor { get; set; } = string.Empty;
  public string Area { get; set; } = string.Empty;
  public List<string> Attributes { get; set; } = new();
  public string BuildingId { get; set; } = string.Empty;
}

/// Partial room, used by update. Null fields are left unchanged.
public class RoomPatchDto
{
  public string? Name { get; set; }
  public string? Description { get; set; }
  public string? Floor { get; set; }
  public string? Area { get; set; }
  public List<string>? Attributes { get; set; }
  public string? BuildingId { get; set; }
}

/// POST /api/room/create
public class CreateRoomRequest : AuthRequest
{
  public RoomDto? Room { get; set; }
}

/// POST /api/room/update
public class UpdateRoomRequest : AuthRequest
{
  public string Id { get; set; } = string.Empty;
  public RoomPatchDto? Room { get; set; }
}
