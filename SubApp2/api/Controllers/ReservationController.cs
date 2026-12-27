using Microsoft.AspNetCore.Mvc;
using StudyBookingTool.DAL;
using StudyBookingTool.DTOs;
using StudyBookingTool.Models;

namespace StudyBookingTool.Controllers;

[Route("api/reservation")]
public class ReservationController : ApiControllerBase
{
  private readonly IReservationRepository _reservationRepository;
  private readonly IRoomRepository _roomRepository;
  private readonly ILogger<ReservationController> _logger;

  public ReservationController(
    IUserRepository userRepository,
    IReservationRepository reservationRepository,
    IRoomRepository roomRepository,
    ILogger<ReservationController> logger) : base(userRepository, logger)
  {
    _reservationRepository = reservationRepository;
    _roomRepository = roomRepository;
    _logger = logger;
  }

  // POST: api/reservation/list
  // The caller's own reservations.
  [HttpPost("list")]
  public async Task<IActionResult> List(AuthRequest model)
  {
    try
    {
      var (user, authError) = await RequireUserAsync(model.Token);
      if (authError != null) return authError;
      
      var reservations = await _reservationRepository.GetReservationsByMailAsync(user!.Mail);
      return Ok(reservations.Select(ToDto));
    }
    catch (Exception e)
    {
      _logger.LogError(e, "[ReservationController] Could not retrieve reservations");
      return Fail(500, "Could not retrieve reservations.");
    }
  }

  // POST: api/reservation/listAll
  // Every reservation (admin only).
  [HttpPost("listAll")]
  public async Task<IActionResult> ListAll(AuthRequest model)
  {
    try
    {
      var (_, authError) = await RequireAdminAsync(model.Token);
      if (authError != null) return authError;

      var reservations = await _reservationRepository.GetAllReservationsAsync();
      return Ok(reservations.Select(ToDto));
    }
    catch (Exception e)
    {
      _logger.LogError(e, "[ReservationController] Could not retrieve all reservations");
      return Fail(500, "Could not retrieve reservations.");
    }
  }

  // POST: api/reservation/create
  // An admin can book for someone else by sending "mail".
  [HttpPost("create")]
  public async Task<IActionResult> Create(CreateReservationRequest model)
  {
    try
    {   
      var (user, authError) = await RequireUserAsync(model.Token);
      if (authError != null) return authError;
      
      var error = await ReservationErrorAsync(model.RoomId, model.Date, model.StartTime, model.EndTime);
      if (error != null)
      {
        _logger.LogWarning("[ReservationController] Invalid reservation on create: {Error}", error);
        return Fail(400, error);
      }

      // Only an admin can book for someone else
      var mail = user!.Mail;
      var otherMail = user.IsAdmin ? Validation.NormalizeMail(model.Mail) : "";
      if (otherMail != "")
      {
        if (await _userRepository.GetUserAsync(otherMail) == null) {
          _logger.LogWarning("[ReservationController] Admin tried to book for a user that does not exist");
          return Fail(400, "User not found.");
        }
        mail = otherMail;
      }

      var reservation = new Reservation
      {
        Id = Guid.NewGuid().ToString(),
        Mail = mail,
        RoomId = model.RoomId,
        Date = model.Date,
        StartTime = model.StartTime,
        EndTime = model.EndTime
      };

      if (!await _reservationRepository.IsRoomAvailableAsync(reservation))
      {
        _logger.LogWarning(
          "[ReservationController] Room {RoomId} is not available on {Date} from {Start} to {End}",
          reservation.RoomId, reservation.Date, reservation.StartTime, reservation.EndTime);
        return Fail(409, "The room is already booked in this time range.");
      }

      await _reservationRepository.CreateReservationAsync(reservation);
      return StatusCode(201, ToDto(reservation));
    }
    catch (Exception e)
    {
      _logger.LogError(e, "[ReservationController] Fail when creating reservation");
      return Fail(500, "Could not create reservation.");
    }
  }

  // POST: api/reservation/update
  // The owner or an admin can change room, date and times.
  [HttpPost("update")]
  public async Task<IActionResult> Update(UpdateReservationRequest model)
  {
    try
    { var (user, authError) = await RequireUserAsync(model.Token);
      if (authError != null) return authError;
      
      var reservation = await _reservationRepository.GetReservationByIdAsync(model.Id);
      if (reservation == null)
      {
        _logger.LogWarning("[ReservationController] There is no reservation with this ID: {Id}", model.Id);
        return Fail(404, "Reservation not found.");
      }
      if (!CanModify(user!, reservation)){
        _logger.LogWarning("[ReservationController] A user tried to update reservation {Id} that is not theirs", model.Id);
        return Fail(403, "Not your reservation.");
      }

      // Missing fields keep their current value
      var patch = model.Reservation ?? new ReservationPatchDto();
      var roomId = patch.RoomId ?? reservation.RoomId;
      var date = patch.Date ?? reservation.Date;
      var startTime = patch.StartTime ?? reservation.StartTime;
      var endTime = patch.EndTime ?? reservation.EndTime;

      var error = await ReservationErrorAsync(roomId, date, startTime, endTime);
      if (error != null)
      {
        _logger.LogWarning("[ReservationController] Invalid reservation on update: {Error}", error);
        return Fail(400, error);
      }

      var candidate = new Reservation
      {
        Id = reservation.Id,
        RoomId = roomId,
        Date = date,
        StartTime = startTime,
        EndTime = endTime
      };
      if (!await _reservationRepository.IsRoomAvailableAsync(candidate))
      {
        _logger.LogWarning("[ReservationController] Room {RoomId} is not available when updating reservation {Id}", roomId, model.Id);
        return Fail(409, "The room is already booked in this time range.");
      }

      reservation.RoomId = roomId;
      reservation.Date = date;
      reservation.StartTime = startTime;
      reservation.EndTime = endTime;
      await _reservationRepository.UpdateReservationAsync(reservation);

      _logger.LogInformation("Reservation {Id} was updated", model.Id);
      return Ok(ToDto(reservation));
    }
    catch (Exception e)
    {
      _logger.LogError(e, "[ReservationController] Could not update reservation {Id}", model.Id);
      return Fail(500, "Could not update reservation.");
    }
  }

  // POST: api/reservation/delete
  [HttpPost("delete")]
  public async Task<IActionResult> Delete(IdRequest model)
  {
   try
    { 
      var (user, authError) = await RequireUserAsync(model.Token);
      if (authError != null) return authError;
      
      var reservation = await _reservationRepository.GetReservationByIdAsync(model.Id);
      if (reservation == null) {
        _logger.LogWarning("[ReservationController] No reservation to delete with this id: {Id}", model.Id);
        return Fail(404, "Reservation not found.");
      }
      if (!CanModify(user!, reservation)) {
        _logger.LogWarning("[ReservationController] A user tried to delete reservation {Id} that is not theirs", model.Id);
        return Fail(403, "Not your reservation.");
      }

      await _reservationRepository.DeleteReservationAsync(reservation);
      _logger.LogInformation("Reservation {Id} was deleted", model.Id);
      return NoContent();
    }
    catch (Exception e)
    {
      _logger.LogError(e, "[ReservationController] Could not delete reservation {Id}", model.Id);
      return Fail(500, "Could not delete reservation.");
    }
  }

  // ---------- Helpers ----------

  // True if the user owns the reservation, or is an admin.
  private static bool CanModify(User user, Reservation reservation)
  {
    return reservation.Mail == user.Mail || user.IsAdmin;
  }

  // Returns an error message, or null when the reservation is valid.
  private async Task<string?> ReservationErrorAsync(string? roomId, string? date, int startTime, int endTime)
  {
    if (roomId == null || !await _roomRepository.RoomExistsAsync(roomId)) return "Room not found.";
    return Validation.ReservationTimeError(date, startTime, endTime);
  }

  private static ReservationDto ToDto(Reservation reservation) => new()
  {
    Id = reservation.Id,
    Mail = reservation.Mail,
    RoomId = reservation.RoomId,
    Date = reservation.Date,
    StartTime = reservation.StartTime,
    EndTime = reservation.EndTime
  };
}
