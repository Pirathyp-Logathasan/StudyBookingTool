namespace StudyBookingTool.Models;

public class Building
{
  public string Id { get; set; } = string.Empty; // Unique id, e.g. "PS" or a generated GUID
  public required string Name { get; set; } // Name of the building, e.g. Pilestredet
  public string? Address { get; set; } // Street address, e.g. Pilestredet 35
}
