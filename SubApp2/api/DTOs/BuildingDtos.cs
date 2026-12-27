using System.Text.Json.Serialization;

namespace StudyBookingTool.DTOs;

public class BuildingDto
{
  public string Id { get; set; } = string.Empty;
  public string Name { get; set; } = string.Empty;

  [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
  public string? Address { get; set; }
}

/// Building without id (create) or with every field optional (update).
public class BuildingPatchDto
{
  public string? Name { get; set; }
  public string? Address { get; set; }
}

/// POST /api/building/create
public class CreateBuildingRequest : AuthRequest
{
  public BuildingPatchDto? Building { get; set; }
}

/// POST /api/building/update
public class UpdateBuildingRequest : AuthRequest
{
  public string Id { get; set; } = string.Empty;
  public BuildingPatchDto? Building { get; set; }
}
