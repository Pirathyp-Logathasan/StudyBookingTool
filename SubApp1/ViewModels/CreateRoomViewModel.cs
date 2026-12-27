using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using StudyBookingTool.Models;
namespace StudyBookingTool.ViewModels;

/*This viewmodel is responsible for creating Rooms*/

public class CreateRoomViewModel
{

  // Input from user
  // Validates the room number to ensure it is provided, 
  // follows an accepted format (numbers only or a combination of letters and numbers), 
  // and does not exceed 10 characters

  [Required (ErrorMessage = "Please enter a room number.")]
  [RegularExpression(@"^(?:\d{1,4}|[A-Za-z]{1,3}-?\d{1,4})$",
  ErrorMessage = "Please enter a valid room number, e.g. RS-103, C146, B136, A-12, 103 or 2330.")]
  [StringLength(10, ErrorMessage = "Room number cannot exceed 10 characters.")]
  public string RoomNumber {get; set;} = "";

  [Required (ErrorMessage = "Please select an area.")]
  public string Area {get; set;} = "";

  
  [Required (ErrorMessage ="Please select a building.")]
   public int? BuildingId {get; set;}


  [Range (1,12, ErrorMessage = "Capacity must be between 1 and 12.")]
   public int Capacity {get; set;}

  [Range (-1,10, ErrorMessage = "Floor must be between -1 and 10")]
    public int Floor {get; set;} 

    // Ids of the attributes the user needs/wants.
    public List <int> AttributeIds {get; set;} = new ();

    // --- Lists used to build the form ---
    // --- Loaded from the db (areas, buildings and attributes)

    public List <string> AllAreas {get; set;} = new();
    public List <Building> Buildings {get; set;} = new();

    public List <StudyBookingTool.Models.Attribute> Attributes {get; set;} = new();

    

    

    



  










}