
/*

  This line defines a namespace calles itpe3200_basic_project.Sub_application1_StudyRoomBooking.Models.

  This particular namespace suggests that the code belongs to a Models folder within the 
  Sub-application1-StudyRoomBooking application. 
*/

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace StudyBookingTool.Models;


/*

  This class represents a study room with its properties.

  Required keyword is used to indicate that the Area and Building properties 
  must be provided when creating an instance of the Room class.
*/
public class Room { 
  
  public int RoomId {get; set;} // Represents the unique identifier for the room.

  public string? Area {get;set;}
  
  // Foreign key referencing the Building that the room belongs to.
  public int BuildingId {get; set;}

  // Navigation property providing access to the building associated with the room. 
  public virtual Building Building {get; set;} = null!;

  // Represents the room number
  public string? RoomNumber {get; set;}

  // [Range] = making sure a numeric value is within a specific range. 
  [Range (1, 12, ErrorMessage = 
  "Capacity must be between 1 and 12.")] 
  // Represents the maximum number of people that the room can accommodate.
  public int Capacity {get; set;}

  // Ensures that the floor number is within the specified range. 
  [Range (-1, 10, ErrorMessage =
  "Floor must be between -1 and 10")]
  // Represents the floor number where the room is located. 
  public int Floor {get; set;} 
  
  public virtual ICollection<Reservation> Reservations {get; set;} = new List<Reservation>();
  public virtual ICollection<Attribute> Attributes {get; set;} = new List<Attribute>();
}