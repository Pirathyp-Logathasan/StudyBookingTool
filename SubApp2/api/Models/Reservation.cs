namespace StudyBookingTool.Models;

/*
  A booking of a room for a time range on one date.
  Date is stored as "YYYY-MM-DD", times as minutes after midnight (0-1440).
*/
public class Reservation
{
  public string Id { get; set; } = string.Empty;
  public string Mail { get; set; } = string.Empty; // The user who owns the reservation
  public string RoomId { get; set; } = string.Empty;
  public string Date { get; set; } = string.Empty;
  public int StartTime { get; set; }
  public int EndTime { get; set; }

  public virtual Room? Room { get; set; }
}
