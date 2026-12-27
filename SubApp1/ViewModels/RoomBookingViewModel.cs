
using System.ComponentModel.DataAnnotations;
using StudyBookingTool.Models;

// Represents the data required to search for available study rooms. 
// It stores the user's search criteria.

namespace StudyBookingTool.ViewModels
{
  
  public class RoomBookingViewModel
  {
    
    public DateTime Date {get; set;}

    public int StartTime {get; set;}

    public int EndTime {get; set;}

    // The currently selected area.
    public string? Area {get; set;}

    // All available areas.
    public List<string> AllAreas {get; set;} = new();

    // Attributes selected by the user.
    public List <int> AttributeIds {get; set;} = new();
  
    // All available attributes that users can filter by.
    // Uses the full namespace to avoid confusion with System.Attribute.
     public List <StudyBookingTool.Models.Attribute> Attributes {get; set;} = new();

    public int? BuildingId {get; set;}

    public List <Building> Buildings {get; set;} = new();
    public string? RoomNumber {get; set;}

    public int Capacity {get; set;}

    public int? ReservationId {get; set;}

    public List <RoomSearchResultViewModel> SearchResults {get; set;}
    = new List<RoomSearchResultViewModel> ();

    public bool HasSearched {get; set;}
  }
}