namespace StudyBookingTool.DTOs;

public class AttributeDto
{
  public string Id { get; set; } = string.Empty;
  public string Description { get; set; } = string.Empty;
}

public class AttributePatchDto
{
  public string? Description { get; set; }
}

/// POST /api/attribute/create. Id may be empty, the server then makes one.
public class CreateAttributeRequest : AuthRequest
{
  public AttributeDto? Attribute { get; set; }
}

/// POST /api/attribute/update
public class UpdateAttributeRequest : AuthRequest
{
  public string Id { get; set; } = string.Empty;
  public AttributePatchDto? Attribute { get; set; }
}
