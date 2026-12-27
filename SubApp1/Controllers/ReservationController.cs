

using Microsoft.AspNetCore.Mvc;
using StudyBookingTool.DAL;
using StudyBookingTool.Models;
using StudyBookingTool.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;




namespace StudyBookingTool.Controllers;

// Requires the user to be logged in for every task in this controller. 
// Unauthenticated users are redirected to the login page. 
[Authorize (Roles = "Admin,Student")] 
public class ReservationController : Controller

{
  private readonly IReservationRepository _reservationRepository;
  private readonly IRoomRepository _roomRepository;
  private readonly ILogger<ReservationController> _logger;
  private readonly UserManager <IdentityUser> _userManager;
 
// Constructor for ReservationController.
  public ReservationController (
    IReservationRepository reservationRepository,
    IRoomRepository roomRepository,
    ILogger<ReservationController> logger,
    UserManager<IdentityUser> userManager)
  {
    _reservationRepository = reservationRepository;
    _roomRepository = roomRepository;
    _logger = logger;
    _userManager = userManager;
  }

  // Show all reservations stored in the database
public async Task <IActionResult> ReservationList()
  {
    var userId = _userManager.GetUserId(User);

    if (userId == null)
    {
      _logger.LogWarning("[ReservationController] Reservation list was requested without a logged in user id");
      return NotFound();
    }
    try{

      List<Reservation> reservations;

      if (User.IsInRole("Admin"))
      {
        //Admin can see all reservation
        reservations = await _reservationRepository.GetAllReservationsWithRoomAsync();
      }
      else
      {
        //Student can only see their own reservations
        reservations = await _reservationRepository.GetreservationByUserIdAsync(userId);
      }

    //Convert each reservation into a ViewModel
    var reservationViewModel = reservations.Select(reservation => 
    {
      var status = GetReservationStatus (reservation);

      return new ReservationViewModel
      {
        ReservationDetail = reservation,
        RoomDetail = reservation.Room!,
        Status = status,
        CanEdit = User.IsInRole("Admin") || status == "Upcoming",
        OwnerEmail = reservation.User?.Email ?? ""
      };

    }).ToList();

    return View (reservationViewModel);
    }
    catch(Exception e)
    {
      _logger.LogError(e, "[ReservationController] Reservations could not be retrived from database");
      return StatusCode(500);
    }
  }

  [HttpPost]
  // Displays a conformation page where the user can review and conform the reservation. 
  public async Task <IActionResult> CreateConfirm (Reservation reservation)
  {
    //Find the selected room
    try{
    var room = await _roomRepository.GetRoomByIdAsync(reservation.RoomId);

    if (room == null)
    {
      _logger.LogError("[ReservationController]Room not found");
      return NotFound();
      
    }
    // Creates  a ViewModel containing the room and reservation details
    var viewModel = new ReservationViewModel
    {
      RoomDetail = room,
      ReservationDetail = reservation
    };

    // Sends the ViewModel to the confirmation view
    return View (viewModel);
    }
    catch (Exception e)
    {
      _logger.LogError(e,"[ReservationController]Could not confirm the creation of a room.");
      return Problem("Could not create new room.");
    }
  }

  [HttpPost]

  // Handles the cration of a new reservation --> CreateConfirm.cshtml 
  public async Task <IActionResult> CreateReservation (Reservation reservation)
  {

    ModelState.Remove(nameof(Reservation.UserId));
    ModelState.Remove(nameof(Reservation.User));
    try{
      if(reservation.EndTime <= reservation.StartTime)
      {
        ModelState.AddModelError("", "End time must be after start time.");
        _logger.LogWarning("[ReservationController] Reservation rejected, end time {EndTime} is not after start time {StartTime}",
        reservation.EndTime, reservation.StartTime); 
      }
        else if (!IsReservationDateValid(reservation))
      {
      ModelState.AddModelError("", "Reservation date is invalid");
      }
      else if (!await IsRoomAvailable(reservation))
      {
        ModelState.AddModelError("", $"Room is unabailable between {reservation.StartTime} and {reservation.EndTime}.");
        _logger.LogWarning("[ReservationController] Reservation rejected, room {RoomId} is not available on {Date}", 
        reservation.RoomId, reservation.ReservationDate);  
      }

      if (!ModelState.IsValid)
      {
        var room = await _roomRepository.GetRoomByIdAsync(reservation.RoomId);

        if(room == null)
        {
          _logger.LogError("[ReservationController]Room not found");
          return NotFound();
        }

        var confirmationModel = new ReservationViewModel
        {
          RoomDetail = room,
          ReservationDetail = reservation
        };
        return View ("CreateConfirm", confirmationModel);
      }

      //Existing reservation --> update 
      if(reservation.Id != 0)
      {
        var existingReservation = await _reservationRepository.GetReservationByIdAsync(reservation.Id);

        if (existingReservation == null)
        {
          _logger.LogError("[ReservationController]No existing reservation");
          return NotFound();
        }

        if(!CanModify(existingReservation)) return Forbid();

        if(!CanEditReservation(existingReservation))
        {
          TempData ["ReservationErrorMessage"] = 
          $"Reservation #{reservation.Id} can no longer be edited because it has already started.";

          _logger.LogWarning
        ("[ReservationController] Reservation {ReservationId} cannot be edited because it has already started.",
          reservation.Id);
          return RedirectToAction(nameof(ReservationList));
          
        }

        existingReservation.RoomId = reservation.RoomId;
        existingReservation.ReservationDate = reservation.ReservationDate;
        existingReservation.StartTime = reservation.StartTime;
        existingReservation.EndTime = reservation.EndTime;

        await _reservationRepository.UpdateReservationAsync(existingReservation);
        _logger.LogInformation("[ReservationController] Reservation {ReservationId} was updated by user {UserId}", 
          existingReservation.Id, _userManager.GetUserId(User));    

        TempData ["ReservationSuccessMessage"] = $"Reservation #{reservation.Id} has been successfully updated!";

        return RedirectToAction(nameof(ReservationList));
      }

      //New reservation --> create  

      // Get the info of the currently logged in user 
      var userId = _userManager.GetUserId(User);
      if(userId == null){
        _logger.LogWarning("[ReservationController] Reservation could not be created, no logged in user id");
        return Forbid();
      }
      // Create a reservation linked to the currently logged in user 
      reservation.UserId = userId; 

      await _reservationRepository.CreateReservationAsync(reservation);
      _logger.LogInformation("[ReservationController] Reservation {ReservationId} was created by user {UserId}",
        reservation.Id, userId);   

      // Success message to show the user that the reservation was created.
      TempData ["ReservationSuccessMessage"] = $"Reservation #{reservation.Id} has been successfully created!"; 

      return RedirectToAction(nameof(ReservationList));
    }
    catch (Exception e)
    {
      _logger.LogError(e,"[ReservationController] Fail when creating Reservation");
      return Problem(); //check if this is correct returning method.
    }
  }

// Get the reservation to be updated
[HttpGet]
public async Task <IActionResult> UpdateReservation (int id)
  {
    try
    {
      
    // Retrieves the reservation by its ID, including the associated room. 
    var reservation = await _reservationRepository.GetReservationWithRoomAsync(id);

    // Return an error if the reservation does not exist
    if (reservation == null)
    {
      _logger.LogError("[ReservationController] Reservation does not exist.");
      return NotFound("Did not find reservation.");
    }

    if(!CanModify(reservation)) return Forbid();

    if (reservation.Room == null)
    {
      _logger.LogWarning("[ReservationController] Room not Found");
      return NotFound ("The room associated with this reservation was not found.");
    } 

    // Check whether the reservation is still eligible for editing.
    // If the reservation has already started, prevent the user from making changes. 
    if (!CanEditReservation(reservation))
    {
       TempData ["ReservationErrorMessage"] = 
       $"Reservation #{reservation.Id} can no longer be edited because it has already started.";

       _logger.LogWarning
       ("[ReservationController] Reservation {ReservationId} cannot be edited because it has already started.",
        id);
        return RedirectToAction(nameof(ReservationList));
    }

    // Buildings for the dropdown (only those with rooms in the reservation's area).
    var buildings = await _roomRepository.GetBuildingsAsync(reservation.Room.Area);
    
    // Retrieve all available areas from the database.
    var allAreas = await _roomRepository.GetAllAreasAsync();

    // Retrive allAttributes for room.
    var attributes = await _roomRepository.GetAllAttributesAsync();
        
     /*Create a ViewModel containing both the 
      reservation details and the related room details.*/

    /*Send the ViewModel to the view so it can display 
    information about the reservation and the room.*/

    var viewModel = new ReservationViewModel
    {
      ReservationDetail = reservation,
      RoomDetail = reservation.Room,
      Buildings = buildings,
      BuildingId = reservation.Room.BuildingId,

      SearchCriteria = new RoomBookingViewModel
      {
        Date = reservation.ReservationDate.Date < DateTime.Today
        ? DateTime.Today
        : reservation.ReservationDate,
        StartTime = reservation.StartTime,
        EndTime = reservation.EndTime,
        Area = reservation.Room.Area,
        AllAreas = allAreas,
        
        BuildingId = reservation.Room.BuildingId,
        Capacity = reservation.Room.Capacity,
        ReservationId = reservation.Id,
        Buildings = buildings,

        Attributes = attributes,
        AttributeIds = new List<int>()
      }
    };

    return View (viewModel);
    }
    catch(Exception e)
    {
      _logger.LogError(e,"[ReservationController] updating reservation failed");
      return Problem("Did not succeed with update reservation request.");
    }
  }

    // Determines the reservation status by comparing its start and end times with
    // the current date and time.
    private string GetReservationStatus (Reservation reservation) {

      DateTime dateNow = DateTime.Now;

      DateTime reservationStart = reservation.ReservationDate
      .AddMinutes(reservation.StartTime);

      DateTime reservationEnd = reservation.ReservationDate
      .AddMinutes(reservation.EndTime);

      if (dateNow < reservationStart)
    {
      return "Upcoming";
    }
    if(dateNow < reservationEnd)
    {
      return "Current";
    }
    return "Previous";
    }

    /*-----------Helping method----------*/

  // Checks whether a reservation is eligible for editing by comparing
  // its start date and time with the current date and time. 
  private bool CanEditReservation(Reservation reservation)
  {
    DateTime reservationStart = reservation.ReservationDate
    .AddMinutes(reservation.StartTime);

    if (reservationStart > DateTime.Now)
    {
      return true;
    }
    return false;
    
  }

  // Return true if the logged in user owns the reservation, or is an admin. 
  private bool CanModify (Reservation reservation)
  {
    return reservation.UserId == _userManager.GetUserId(User) || User.IsInRole("Admin");
  }
  
  // Finds the reservation using the provided ID.
  // If the reservation does not exist, return NotFound().
  // Otherwise, pass the reservation to the DeleteConfirm view for confirmation.

  [HttpGet]
  public async Task<IActionResult> DeleteConfirm (int id)
  {
    try
    {
      // Retrieve the reservation by its Id, including its associated room. 
    var reservation = await _reservationRepository.GetReservationWithRoomAsync(id);
    

    if (reservation == null)
    {
      _logger.LogError("[ReservationControl] Reservation does not exist could not find with {id:0000}",id);
      return NotFound();
    }
    if(!CanModify(reservation)) return Forbid();

    var viewModel = new ReservationViewModel
    {
      ReservationDetail = reservation,
      RoomDetail = reservation.Room!
    };
    return View (viewModel);
    }
    catch(Exception e)
    {
      _logger.LogError(e,"[ReservationController] Deleting Reservation Failed");
      return Problem("Did not confirm deletion");
    }
  }

  // Finds the reservation using the provided ID.
  // If the reservation does not exist, return NotFound().
  // Otherwise, remove the reservation, save the changes to the database,
  // and redirect the client to the ReservationList page. 
  [HttpPost]
  public async Task <IActionResult> DeleteConfirmed (int id)
  {
    try //try to savechanges to the database, if not NotFound is return and error is logged.
    { 
         // Retrieve the reservation by its ID. 
    var reservation = await _reservationRepository.GetReservationByIdAsync(id);
    if (reservation == null)
    {
      _logger.LogError("[ReservationControl] Reservation does not exist could not find with {id:0000}",id);
      return NotFound();
    }
    if(!CanModify(reservation)) return Forbid();
    // Delete the reservation and save the changes to the db.
    await _reservationRepository.DeleteReservationAsync(reservation);
    _logger.LogInformation("[ReservationController] Reservation {ReservationId} was deleted by user {UserId}", 
      reservation.Id, _userManager.GetUserId(User));

    // Set a success message after the reservation has been deleted. 
    TempData ["ReservationSuccessMessage"] = $"Reservation #{reservation.Id} has been successfully deleted!";

    return RedirectToAction(nameof(ReservationList));
    }
    catch(Exception e)
    {
      _logger.LogError(e,"[ReservationControl] Could not confirm deletion for reservation {id}", id);
      return Problem ("The reservation could not be deleted.");
    }
  }
  // Checks whether the reservation date is valid 
  private bool IsReservationDateValid(Reservation reservation)
  {
    DateTime today = DateTime.Today;
    DateTime maxDate = today.AddMonths(3);

    if(reservation.ReservationDate.Date < today || 
        reservation.ReservationDate.Date > maxDate)
    {
      _logger.LogWarning(
        "[ReservationController] Invalid reservation date: {Date}",
        reservation.ReservationDate
      );
      return false;
      
    }
    return true;
  }
  // Checks whether the requested room is available.
  private async Task<bool> IsRoomAvailable(Reservation reservation)
  {
    
    return await _reservationRepository.IsRoomAvailableAsync (reservation);
    
  }
}



