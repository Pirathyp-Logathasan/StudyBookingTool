/*

  This line defines a namespace calles StudyBookingTool.Models.

  This particular namespace suggests that the code belongs to a Models folder within the 
   StudyBookingTool application. 

*/
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace StudyBookingTool.Models;


/*

  This class represents a specific study session talking place in a room.

  It contains information about the date and time of the session,
  and which study room is being used.

  DateTime are built-in C# data types used for handling date and time-related values.
  Source: https://www.tutorialsteacher.com/csharp/csharp-datetime

*/

public class Reservation
{
  public int Id { get; set; } // Represents the unique identifier for the study session.

  //Identifies the user who created the reservation.
  public string? UserId {get; set;} 
  public virtual IdentityUser? User {get; set;}
  
  public int RoomId { get; set; } // Represents the unique identifier of the room where the study session takes place.

  [Required]
  public DateTime ReservationDate {get; set;} // Represents the date of the study session.

  [Range(0, 1439, ErrorMessage = "Start time must be between 00:00 and 23:59.")] // Ensures the start time is between 00:00 and 23:59.
  public int StartTime {get; set;} // Represents the start time of the study session.

   [Range(1, 1440, ErrorMessage = "End time must be between 00:01 and 24:00.")] // Ensures the end time is between 00:01 and 24:00
  public int EndTime {get; set;} // Represents the end time of the study session.

  public virtual Room? Room {get; set;} = null!;
}

