namespace StudyBookingTool.DTOs;

/// The Reservation type the client sees.
public class ReservationDto
{
  public string Id { get; set; } = string.Empty;
  public string Mail { get; set; } = string.Empty;
  public string RoomId { get; set; } = string.Empty;
  public string Date { get; set; } = string.Empty; // "YYYY-MM-DD"
  public int StartTime { get; set; } // Minutes after midnight
  public int EndTime { get; set; }
}

/// Partial ReservationInput, used by update. Null fields are left unchanged.
public class ReservationPatchDto
{
  public string? RoomId { get; set; }
  public string? Date { get; set; }
  public int? StartTime { get; set; }
  public int? EndTime { get; set; }
}

/// POST /api/reservation/create. Mail lets an admin book for someone else.
public class CreateReservationRequest : AuthRequest
{
  public string RoomId { get; set; } = string.Empty;
  public string Date { get; set; } = string.Empty;
  public int StartTime { get; set; }
  public int EndTime { get; set; }
  public string? Mail { get; set; }
}

/// POST /api/reservation/update
public class UpdateReservationRequest : AuthRequest
{
  public string Id { get; set; } = string.Empty;
  public ReservationPatchDto? Reservation { get; set; }
}
