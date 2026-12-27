
using StudyBookingTool.Models;

namespace StudyBookingTool.ViewModels;

// Represents the information displayed when confirming or viewing a study room reservation. 
// It combines reservation details with room information and any
// relevant search criteria needed by the view. 

// This ViewModel is used across the application 
// wherever reservation-related information is needed. 

public class ReservationViewModel
{
  public required Room RoomDetail {get; set;}
  public required Reservation ReservationDetail {get;set;}
  
  public List <Building> Buildings {get; set;} = new();

  public List<RoomSearchResultViewModel> SearchResult {get; set;} = new();

  public int? BuildingId{get; set;}

  // Reuses RoomBookingViewModel to handle search inputs and validation. 
  public RoomBookingViewModel SearchCriteria {get; set;} = new ();

  // Indicates whether the reservation can still be edited. 
  public bool CanEdit {get; set;}

  // Stores the current status of the reservation (Upcoming, Current or Previous).
  public string Status {get; set;} = "";

  public string OwnerEmail {get; set;} = "";
}

