
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using StudyBookingTool.Models;

namespace StudyBookingTool.ViewModels;

// Represents a study room returned by a room search.
// It contains the room information and indicates whether the room 
// is available for the selected date and time. 
public class RoomSearchResultViewModel
{
  //Represents the study room that was found by the search 
  public Room Room {get; set;} = null!;

  //Indicates whether the study room is available at the requested date and time. 
  public bool IsAvailable {get; set;}

  //The date and time selected by the user
  public int? ReservationId {get; set;}
  public DateTime ReservationDate {get; set;}
  public int StartTime {get; set;}
  public int EndTime {get; set;}
}