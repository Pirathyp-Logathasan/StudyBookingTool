using Microsoft.AspNetCore.Mvc;
using StudyBookingTool.DAL;
using StudyBookingTool.Models;
using StudyBookingTool.ViewModels;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;




namespace StudyBookingTool.Controllers;

/*
  Summary:
  - Handles study room booking and room searches.
  - Handeles CRUD for room  
  - Provides building information through a JSON endpoint.
  - Handles room searches when editing existing reservations.
*/

// Requires the user to be logged in for every task in this controller. 
// Unauthenticated users are redirected to the login page. 
[Authorize (Roles = "Admin,Student")] 
public class RoomController : Controller
{

  private readonly IRoomRepository _roomRepository;
  private readonly IReservationRepository _reservationRepository;
  private readonly ILogger<RoomController> _logger;

  public RoomController(
    IRoomRepository roomRepository,
    IReservationRepository reservationRepository,
    ILogger<RoomController> logger)
  {
    _roomRepository = roomRepository;
    _reservationRepository = reservationRepository;
    _logger = logger;
  }

  // Shows the booking page with default values (no search performed yet).
  public async Task<IActionResult> RoomBooking(string? area)
  {

    try
    {
      // Retrieve rooms belonging to the selected area (all rooms if no area is selected).
      var rooms = await _roomRepository.GetRoomsForAreaAsync(area);

      // Retrieve buildings for the building dropdown menu. 
      var buildings = await _roomRepository.GetBuildingsAsync(area);

      // Retrieve all available areas from the database.
      var allAreas = await _roomRepository.GetAllAreasAsync();

      // Retrive attributes belonging to rooms. 
      var attributes = await _roomRepository.GetAllAttributesAsync();

      // Create the main ViewModel for the booking page and fill the form with default values.
      var model = new RoomBookingViewModel
      {
        Date = DateTime.Today, // Default date is today.
        StartTime = (int)DateTime.Now.TimeOfDay.TotalMinutes, // Now (in min since midnight).
        EndTime = (int)DateTime.Now.AddHours(1).TimeOfDay.TotalMinutes, // One hour from now
        Area = area ?? "", // Selected area, or empty string if none.
        AllAreas = allAreas,
        Capacity = 2, // Default minimum capacity.
        Buildings = buildings,
        Attributes = attributes,
        AttributeIds = new List<int>(),

        // IsAvailable is temporarily true for every room until a search is made.
        SearchResults = rooms.Select(room => new RoomSearchResultViewModel
        {
          Room = room,
          IsAvailable = true
        }).ToList(),

        HasSearched = false
      };

      return View(model);
    }
    catch (Exception e)

    {
      // Log unexpected errors when loading the booking page.
      _logger.LogError(e, "[RoomController] Error loading the room booking page for area {Area}",
      area);

      return Problem("An error occurred while loading the booking page.");
    }
  }

  // Searches for rooms based on date, time, area, building and capacity.
  public async Task<IActionResult> SearchRoom(
      DateTime date,
      TimeSpan startTime,
      TimeSpan endTime,
      string? area,
      int? buildingId,
      int capacity,
      List<int>? attributeIds,
      int? reservationId)

  {
    // Logs when a room search starts. 
    _logger.LogInformation(
    "[RoomController] Room search started for date {Date}", date);

    try
    {
      // Retrieve buildings for the building dropdown menu.
      var buildings = await _roomRepository.GetBuildingsAsync(area);

      // Retrieve all available areas from the database.
      var allAreas = await _roomRepository.GetAllAreasAsync();

      // Retrive attributes belonging to room.
      var attributes = await _roomRepository.GetAllAttributesAsync();

      // Create the viewModel with the search parameters. 
      // The form keeps the values the user entered, even if the input is invalid.
      var model = new RoomBookingViewModel
      {
        Date = date, // Selected reservation date. 
        StartTime = (int)startTime.TotalMinutes, // Requested start time.
        EndTime = (int)endTime.TotalMinutes, // Requested end time.
        Area = area ?? "", // Selected area, or empty string if none. 
        AllAreas = allAreas,
        BuildingId = buildingId, // Selected building ID.
        Capacity = capacity, // Minimum required room capacity.
        ReservationId = reservationId, // Reservation ID.
        Buildings = buildings,

        Attributes = attributes,
        AttributeIds = attributeIds ?? new List<int>(),
        SearchResults = new List<RoomSearchResultViewModel>(),
        HasSearched = false // Stays false until a valid search is made. 
      };

      // Invalid input: show the form with error messages and No search result.
      if (!IsSearchInputValid(date, startTime, endTime, capacity))
      {
        return View("RoomBooking", model);
      }
      // Input is valid: search for rooms and check their availability.
      model.SearchResults = await SearchRoomAsync(
        date,
        startTime,
        endTime,
        area,
        buildingId,
        null, // Room number is not used on this page. 
        capacity,
        model.AttributeIds,
        reservationId
      );
      model.HasSearched = true; // Tells the view that the search results should be shown.

      _logger.LogInformation(
        "[RoomController] Room search completed. Found {RoomCount} rooms", model.SearchResults.Count);

      return View("RoomBooking", model);
    }
    catch (Exception e)
    {
      // Logs unexpected errors during the room search.
      _logger.LogError(e, "[RoomController] An error occurred while searching for rooms.");
      return StatusCode(500, "An error occurred while searching for rooms.");
    }
  }

  [HttpGet]
  // Returns buildings with rooms in the selected area as JSON (used by fetch())
  public async Task<IActionResult> GetBuildings(string? area)
  {
    try
    {
      var buildings = await _roomRepository.GetBuildingsAsync(area);

      // Only return the id and name, which is all the dropdown menu needs. 
      return Json(buildings.Select(building => new
      {
        id = building.Id,
        name = building.Name
      }));
    }

    catch (Exception e)
    {
      _logger.LogError(e, "[RoomController] Could not retrieve buildings.");
      return StatusCode(500);
    }
  }

  /*---------------------Rest of CRUD for Room----------------------*/
  [Authorize (Roles = "Admin")] 
  [HttpGet]
  public async Task<IActionResult> ManageRooms()
  {
    try
    {
      var rooms = await _roomRepository.GetRoomsForAreaAsync(null);
      return View(rooms);
    }
    catch (Exception e)
    {
      // Log unexpected errors when loading the page.
      _logger.LogError(e, "[RoomController] Error loading the ManageRooms page");

      return Problem("An error occurred while loading the ManageRooms page.");
    }
  }

  /* -------------Create Room----------*/
  [Authorize (Roles = "Admin")] 
  [HttpGet]
  public async Task<IActionResult> CreateRoom(string? area)
  {
    try
    {


      // Retrieve buildings for the building dropdown menu. 
      var buildings = await _roomRepository.GetBuildingsAsync(area);

      // Retrieve all available areas from the database.
      var allAreas = await _roomRepository.GetAllAreasAsync();

      // Retrive attributes belonging to rooms. 
      var attributes = await _roomRepository.GetAllAttributesAsync();

      var CreateRoomModel = new CreateRoomViewModel
      {
        Area = area ?? "", // Selected area, or empty string if none.
        AllAreas = allAreas,
        Capacity = 2, // Default minimum capacity.
        Buildings = buildings,
        Attributes = attributes,
        AttributeIds = new List<int>(),
      };

      return View(CreateRoomModel);
    }
    catch (Exception e)
    {
      // Log unexpected errors when loading the booking page.
      _logger.LogError(e, "[RoomController] Error loading the room create page for area {Area}",
      area);

      return Problem("An error occurred while loading the create page.");
    }
  }

  // Receives the submitted form, validates it and saves the new room. 
  [Authorize (Roles = "Admin")] 
  [HttpPost]
  public async Task<IActionResult> CreateRoom(CreateRoomViewModel createRoomModel)
  {
    try
    {
      //Check if the form has been passed all its requirements. 
      if (ModelState.IsValid)
      {
        // The selected building must belong to the selected area. 
        var buildingInArea = await _roomRepository.GetBuildingsAsync(createRoomModel.Area);
        // checks that the selected building belongs to the selected area. 
        if (!buildingInArea.Any(building => building.Id == createRoomModel.BuildingId))
        {
          ModelState.AddModelError("BuildingId",
           "The selected building is not in the selected area.");
        }
        // The room number must be unique within the building.
        if (await _roomRepository.RoomNumberExistsAsync(createRoomModel.BuildingId!.Value, createRoomModel.RoomNumber))
        {
          ModelState.AddModelError("RoomNumber",
          "A room with this number already exists in this building.");
        }
      }
      // Invalid input, show the form again
      if (!ModelState.IsValid)
      {
        await LoadCreateRoomListsAsync(createRoomModel);
        return View(createRoomModel);
      }

      var newRoom = new Room
      {
        RoomNumber = createRoomModel.RoomNumber,
        Area = createRoomModel.Area,
        BuildingId = createRoomModel.BuildingId!.Value,
        Capacity = createRoomModel.Capacity,
        Floor = createRoomModel.Floor
      };

      await _roomRepository.AddRoomAsync(newRoom, createRoomModel.AttributeIds);

      _logger.LogInformation("[RoomController] Room {RoomNumber} created", createRoomModel.RoomNumber);

      TempData["RoomSuccessMessage"] = "Room created successfully!";

      // Redirect user
      return RedirectToAction("ManageRooms");
    }
    catch (Exception e)
    {
      _logger.LogError(e, "[RoomController] Error creating room {RoomNumber}", createRoomModel.RoomNumber);
      return Problem("An error occurred while creating the room.");
    }
  }

  //Private method used for CreateRoom.
  // Reloads the lists the form needs. They are not sent back from the form. 
  private async Task LoadCreateRoomListsAsync(CreateRoomViewModel createRoomModel)
  {
    createRoomModel.AllAreas = await _roomRepository.GetAllAreasAsync();
    createRoomModel.Buildings = await _roomRepository.GetBuildingsAsync(createRoomModel.Area);
    createRoomModel.Attributes = await _roomRepository.GetAllAttributesAsync();
  }

  /*-------------Edit Room------------*/

  // Shows the "Edit room" form filled with the current values of the room.
  [Authorize (Roles = "Admin")]  
  [HttpGet]
  public async Task<IActionResult> EditRoom(int id)
  {
    try
    {
      var room = await _roomRepository.GetRoomWithAttributesAsync(id);
      if (room == null)
      {
        _logger.LogWarning("[RoomController] Room is null.");
        return NotFound("Room not found");
      }

      var editRoomModel = new EditRoomViewModel
      {
        RoomId = room.RoomId,
        RoomNumber = room.RoomNumber ?? "",
        Area = room.Area ?? "",
        BuildingId = room.BuildingId,
        Capacity = room.Capacity,
        Floor = room.Floor,
        AttributeIds = room.Attributes.Select(attribute => attribute.Id).ToList()

      };

      await LoadCreateRoomListsAsync(editRoomModel);
      return View(editRoomModel);
    }
    catch (Exception e)
    {
      _logger.LogError(e, "[RoomController] Error loading the edit page for room {RoomId}", id);
      return Problem("An error occurred while loading the edit page.");
    }
  }

  // Receives the submitted form, validates it and updates the room. 
  [Authorize (Roles = "Admin")] 
  [HttpPost]
  public async Task<IActionResult> EditRoom(EditRoomViewModel editRoomModel)
  {
    try
    {
      //The room to change is identified by RoomId (sent as a hidden field in editRoom.cshtml)
      var room = await _roomRepository.GetRoomWithAttributesAsync(editRoomModel.RoomId);
      if (room == null)
      {
        _logger.LogWarning("[RoomController] Room is null.");
        return NotFound("Room not found.");
      }
      if (ModelState.IsValid)
      {
        // The selected building must belong to the selected area.
        var buildingInArea = await _roomRepository.GetBuildingsAsync(editRoomModel.Area);
        if(!buildingInArea.Any(building => building.Id == editRoomModel.BuildingId))
        {
          ModelState.AddModelError("BuildingId", "The selected building is not in the selected area");
        } 
        // The room number must be unique within the building (ignoring this room).
        if (await _roomRepository.RoomNumberExistsAsync


        (editRoomModel.BuildingId!.Value, editRoomModel.RoomNumber, editRoomModel.RoomId))
        {
          ModelState.AddModelError("RoomNumber", "A room with this number exists in this building");
        }
      }

      // if invalid input, show the form again with the error message. 
      if (!ModelState.IsValid)
      {
        await LoadCreateRoomListsAsync(editRoomModel);
        return View(editRoomModel);
      }

      // Copy the new values onto the existing room. 
      room.RoomNumber = editRoomModel.RoomNumber;
      room.Area = editRoomModel.Area;
      room.BuildingId = editRoomModel.BuildingId!.Value;
      room.Capacity = editRoomModel.Capacity;
      room.Floor = editRoomModel.Floor;

      await _roomRepository.UpdateRoomAsync(room, editRoomModel.AttributeIds);
      _logger.LogInformation("[RoomController] Room {RoomNumber} updated", editRoomModel.RoomNumber);

      TempData ["RoomSuccessMessage"] = "Room updated successfully!";
      // return to page 
      return RedirectToAction("ManageRooms");
    }
    catch (Exception e)
    {
      _logger.LogError(e, "[RoomController] Error updating room {RoomId}", editRoomModel.RoomId);
      return Problem("An error occurred while updating the room");
    }
  }


  /*-------------Delete Room------------*/

  /* 
  Confirm Delete of a room. 
  It carries the room that is about to be deleted together with the number of 
  reservations linked to it, so the admin can see the consequences before confirming. 
  */

  [HttpGet]
  [Authorize (Roles = "Admin")] 
  public async Task<IActionResult> DeleteRoom(int id)
  {
    try
    {
      var room = await _roomRepository.GetRoomWithAllDetailAsync(id);

      if (room == null)
      {
        _logger.LogWarning("[RoomController] Room is null.");
        return NotFound("Room not found");
      }

      var reservationCount = await _roomRepository.CountReservationsForRoomAsync(id);


      var deleteRoomModel = new DeleteRoomViewModel
      {
        Room = room,
        CountReservation = reservationCount
      };

      return View(deleteRoomModel);

    }
    catch (Exception e)
    {
      _logger.LogError(e, "[RoomController] Error loading the delete page for room {RoomId}", id);
      return Problem("An error occurred while loading the delete page.");
    }

  }

  // Deletes the room after the admin has confirmed. Its reservations are deleted with it.

  [HttpPost]
  [Authorize (Roles = "Admin")] 
  public async Task<IActionResult> DeleteRoomConfirmed(int id)
  {
    try
    {
      var deleted = await _roomRepository.DeleteRoomAsync(id);
      if (!deleted)
      {
        _logger.LogWarning("[RoomController] No room was found, therefor nothing to delete.");
        return NotFound("Room not found");
      }
      _logger.LogInformation("[RoomController] Room {RoomId} deleted.", id);

      TempData["RoomSuccessMessage"] = "Room deleted successfully!";

      //Change redirection 
      return RedirectToAction("ManageRooms");
    }
    catch (Exception e)
    {
      _logger.LogError(e, "[RoomController] Error deleting room {RoomId}.", id);
      return Problem("An error occurred while deleting the room.");
    }
  }




  /*
    Handles room search on the edit Reservation page (UpdateReservation.cshtml).

    Difference from SearchRoom:
    - The view expects a ReservationViewModel (reservation + room + search),
      not a RoomBookingViewModel, so the existing reservation must be loaded first. 
  
    The form values are stored in model.SearchCriteria so the form keeps what the user entered.
    
  
  */
  [HttpGet]
  public async Task<IActionResult> SearchRoomForUpdate(
    DateTime date,
    TimeSpan startTime,
    TimeSpan endTime,
    string? area,
    int? buildingId,
    string? roomNumber,
    int capacity,
    List<int>? attributeIds,
    int? reservationId // sent as hidden input
  )
  {
    //Logs when a room search starts 
    _logger.LogInformation("[RoomController] Room search on the edit page has started for date {Date}", date);

    try
    {
      // Without an ID we cannot know which reservation is being edited.
      if (reservationId == null)
      {
        _logger.LogWarning("[RoomController] Reservation Id is null.");
        return BadRequest("Reservation Id is required.");
      }
      // Retrieve the reservation together with its associated room.  
      var reservation = await _reservationRepository.GetReservationWithRoomAsync(reservationId.Value);

      if (reservation == null)
      {
        _logger.LogWarning("[RoomController] Reservation is null.");
        return NotFound("Reservation not found");
      }

      if (reservation.Room == null)
      {
        _logger.LogWarning("[RoomController] Reservation room is null.");
        return NotFound("The room associated with this reservation was not found");
      }

      var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
      if(reservation.UserId != currentUserId && !User.IsInRole("Admin"))
      {
        _logger.LogWarning("[RoomController] User {UserId} was denied access to reservation {ReservationId}", currentUserId, reservationId);   
        return Forbid();
      }

      // Retrieve buildings and areas through the room repository. 
      var buildings = await _roomRepository.GetBuildingsAsync(area);
      var allAreas = await _roomRepository.GetAllAreasAsync();
      // Retrive attributes belonging to room.
      var attribute = await _roomRepository.GetAllAttributesAsync();

      var model = new ReservationViewModel
      {
        RoomDetail = reservation.Room,
        ReservationDetail = reservation,
        Buildings = buildings,
        BuildingId = buildingId,

        SearchCriteria = new RoomBookingViewModel
        {
          Date = date, // Selected date for the room search. 
          StartTime = (int)startTime.TotalMinutes, // Requested start time.
          EndTime = (int)endTime.TotalMinutes, // Requested end time.
          Area = area ?? "", // Selected area, or empty string if none. 
          AllAreas = allAreas,
          BuildingId = buildingId, // Selected building ID.
          RoomNumber = roomNumber,
          Capacity = capacity, // Minimum required room capacity.
          ReservationId = reservationId, // Reservation ID.
          Buildings = buildings,
          Attributes = attribute, // Available attributes displayed 
          AttributeIds = attributeIds ?? new List<int>(), // preserve the selected id from form. 
          SearchResults = new List<RoomSearchResultViewModel>(),
          HasSearched = false // Set to true after a valid search is performed.
        }
      };

      if (!IsSearchInputValidForReservation(date, startTime, endTime, capacity))
      {
        return View("~/Views/Reservation/UpdateReservation.cshtml", model);
      }

      //Input is valid: search for rooms and check availability.

      var searchResult = await SearchRoomAsync(
        date,
        startTime,
        endTime,
        area,
        buildingId,
        roomNumber,
        capacity,
        model.SearchCriteria.AttributeIds, // passes the selected attribute IDs from the ViewModel to the room search.
        reservationId
      );


      // Keep the search criteria view model in sync with the search results.
      model.SearchCriteria.SearchResults = searchResult;
      // Tells the view that a search has been made, so it can show
      // "no rooms found" instead of nothing.
      model.SearchCriteria.HasSearched = true;

      _logger.LogInformation(
        "[RoomController] Roomsearch completed. Found {RoomCount} rooms", searchResult.Count);

      return View("~/Views/Reservation/UpdateReservation.cshtml", model);
    }
    catch (Exception e)
    {

      _logger.LogError(e, "[RoomController] An error occurred while searching for rooms for reservation {ReservationId}.", reservationId);
      return StatusCode(500, "An error occurred while searching for room.");
    }
  }


  // ---------------------------Private Helper Methods -------------------------------------

  // Validates search input and adds error to ModelState. 
  // Returns true if everything is valid, otherwise false.

  private bool IsSearchInputValid(
    DateTime date,
    TimeSpan startTime,
    TimeSpan endTime,
    int capacity)

  {

    /*------Date related validation-------*/

    if (date == default)
    {
      ModelState.AddModelError("Date", "Please select a valid date.");
    }
    // The date cannot be before today.
    else if (date.Date < DateTime.Today)
    {
      ModelState.AddModelError("Date", "The date cannot be in the past.");
    }
    else if (date.Date > DateTime.Today.AddMonths(3))
    {
      ModelState.AddModelError("Date", "Please select a date within the next three months.");
    }

    /*------Time related validation-------*/

    // The end time must be after the start time. 
    if (endTime <= startTime)
    {
      ModelState.AddModelError("EndTime", "End time must be after start time.");
    }

    // If the selected date is today, ensure that the start time is not earlier than the current time.
    // Create a TimeSpan representing the current time using only hours and min, ignoring sec. 
    if (date.Date == DateTime.Today 
    && startTime < new TimeSpan(DateTime.Now.Hour,DateTime.Now.Minute,0))
    {
      ModelState.AddModelError("StartTime", "The start time cannot be in the past.");
    }
    // A reservation must be at least 30 minutes long.
    if (endTime - startTime < TimeSpan.FromMinutes(30))
    {
       ModelState.AddModelError("EndTime", "A reservation must be at least 30 minutes long.");
    }

    // Reservation cannot exceed 3 hours.
    if(endTime > startTime.Add(TimeSpan.FromHours(3)))
    {
      ModelState.AddModelError("EndTime", "Reservations cannot exceed 3 hours.");
    }

    /*------Capacity related validation-------*/
  
    if (capacity < 1 || capacity > 12)
    {
      ModelState.AddModelError("Capacity", "Capacity must be between 1 and 12");
    }

    // ModelState is only valid if no errors have been added.
    return ModelState.IsValid;

  }


  /*
    Validates the search input on the Edit Reservation page (UpdateReservation.cshtml)
    and adds an error to ModelState for each problem found.
    Returns true if all input is valid, otherwise false.

    This is a copy of IsSearchInputValid with one difference: the error keys start 
    with "SearchCriteria.". The edit page keeps the search values in
    ReservationViewModel.SearchCriteria, so the keys must match that
    property path. Otherwise asp-validation-for="SearchCriteria.Date" will not
    find the error and no message is shown next to the field. 
  
  */
  private bool IsSearchInputValidForReservation(
    DateTime date,
    TimeSpan startTime,
    TimeSpan endTime,
    int capacity)

  {
    /*------Date related validation-------*/
    if (date == default)
    {
      ModelState.AddModelError("SearchCriteria.Date", "Please select a valid date.");
    }
    // The date cannot be before today.
    else if (date.Date < DateTime.Today)
    {
      ModelState.AddModelError("SearchCriteria.Date", "The date cannot be in the past.");
    }
    else if (date.Date > DateTime.Today.AddMonths(3))
    {
      ModelState.AddModelError("SearchCriteria.Date", "Please select a date within the next three months.");
    }

    /*-------Time related validation-------*/

    // The end time must be after the start time. 
    if (endTime <= startTime)
    {
      ModelState.AddModelError("SearchCriteria.EndTime", "End time must be after start time.");
    }

    // If the selected date is today, ensure that the start time is not earlier than the current time.
    // Create a TimeSpan representing the current time using only hours and min, ignoring sec. 
    if (date.Date == DateTime.Today 
    && startTime < new TimeSpan(DateTime.Now.Hour,DateTime.Now.Minute,0))
    {
      ModelState.AddModelError("SearchCriteria.StartTime", "The start time cannot be in the past.");
    }

    // A reservation must be at least 30 minutes long.
    if (endTime - startTime < TimeSpan.FromMinutes(30))
    {
       ModelState.AddModelError("SearchCriteria.EndTime", "A reservation must be at least 30 minutes long.");
    }

    // Reservation cannot exceed 3 hours.
    if(endTime > startTime.Add(TimeSpan.FromHours(3)))
    {
      ModelState.AddModelError("SearchCriteria.EndTime", "Reservations cannot exceed 3 hours.");
    }

    /*-------Capacity related validation--------*/

    if (capacity < 1 || capacity > 12)
    {
      ModelState.AddModelError("SearchCriteria.Capacity", "Capacity must be between 1 and 12");
    }

    // ModelState is only valid if no errors have been added.
    return ModelState.IsValid;
  }


  // Shared room search. Retrieves matching rooms and checks their availability.
  // Returns every matching room together with whether it is available in the selected time. 
  private async Task<List<RoomSearchResultViewModel>> SearchRoomAsync(
    DateTime date,
    TimeSpan startTime,
    TimeSpan endTime,
    string? area,
    int? buildingId,
    string? roomNumber,
    int capacity,
    List<int>? attributeIds,
    int? reservationId
    )
  {
    // Convert the times to minutes since midnight, which is how they are stored in the database.
    int startMinutes = (int)startTime.TotalMinutes;
    int endMinutes = (int)endTime.TotalMinutes;

    // Retrieve rooms that match the selected search criteria.
    // Empty or null criteria are ignored.
    var rooms = await _roomRepository.GetMatchingRoomsAsync(
      area,
      buildingId,
      roomNumber,
      capacity,
      attributeIds
      );



    // Retrive IDs of rooms with overlapping reservations. 
    var bookedRoomIds = await _roomRepository.GetBookedIdsAsync(
      date,
      startMinutes,
      endMinutes,
      reservationId);

    // Create search results and determine room availability.
    return rooms.Select(room => new RoomSearchResultViewModel
    {
      Room = room,
      IsAvailable = !bookedRoomIds.Contains(room.RoomId),
      ReservationId = reservationId,
      ReservationDate = date,
      StartTime = startMinutes,
      EndTime = endMinutes
    }).ToList();
  }
}
