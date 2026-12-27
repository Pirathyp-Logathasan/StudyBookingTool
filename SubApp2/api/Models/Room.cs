namespace StudyBookingTool.Models;

/*
  A study room. The id is chosen by the admin (e.g. "PS180").
  Attributes are linked many-to-many, and sent to the client as a list of descriptions.
*/
public class Room
{
  public string Id { get; set; } = string.Empty;
  public string Name { get; set; } = string.Empty;
  public string Description { get; set; } = string.Empty;
  public string Floor { get; set; } = string.Empty; // Text, so floors like "1a" or "U1" work
  public string Area { get; set; } = string.Empty; // Campus area, e.g. Pilestredet or Kjeller

  // Foreign key referencing the Building that the room belongs to.
  public string BuildingId { get; set; } = string.Empty;
  public virtual Building Building { get; set; } = null!;

  public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
  public virtual ICollection<Attribute> Attributes { get; set; } = new List<Attribute>();
}
