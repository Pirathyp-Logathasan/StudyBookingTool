using StudyBookingTool.Models;
namespace StudyBookingTool.ViewModels;

/*
  This viewModel is used on the "Delete room" confirmation page. 
  It carries the room that is about to be deleted together with the number of 
  reservations linked to it, so the admin can see the consequences before confirming. 
*/

public class DeleteRoomViewModel
{

  public Room Room {get; set;} = null!;

  public int CountReservation {get; set;}
  

}