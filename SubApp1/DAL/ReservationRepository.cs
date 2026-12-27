
using Microsoft.EntityFrameworkCore;
using StudyBookingTool.Models;

namespace StudyBookingTool.DAL;

public class ReservationRepository : IReservationRepository
{
  private readonly StudyDbContext _db;

  public ReservationRepository (StudyDbContext db)
  {
    _db = db;
  }

  // Retrieves a reservation by its ID, including its associated room.
  public async Task<Reservation?> GetReservationWithRoomAsync(int reservationId)
  {
    return await _db.Reservations
     .Include(reservation => reservation.Room)
      .FirstOrDefaultAsync (reservation => reservation.Id == reservationId);

  }
  // Retrieves all reservations, including their associated rooms.
   public async Task<List<Reservation>> GetAllReservationsWithRoomAsync ()
  {
    return await _db.Reservations
    .Include(reservation => reservation.Room)
    .Include(reservation => reservation.User)
    .OrderBy(reservation => reservation.ReservationDate)
    .ThenBy(reservation => reservation.StartTime)
    .ToListAsync();
  }

  // Retrieves a reservation by its Id.
  public async Task<Reservation?> GetReservationByIdAsync (int reservationId)
  {
    return await _db.Reservations
    .FirstOrDefaultAsync(reservation => reservation.Id == reservationId);
  }

  // Saves changes made to an existing reservation. 
  public async Task UpdateReservationAsync (Reservation reservation)
  {
    _db.Reservations.Update(reservation);
    await _db.SaveChangesAsync();
  }

  // Creates a new reservation and saves it to the database.
  public async Task CreateReservationAsync (Reservation reservation)
  {
    _db.Reservations.Add(reservation);
    await _db.SaveChangesAsync();
  }

  // Delete the reservation and save the changes to the db.
  public async Task DeleteReservationAsync (Reservation reservation)
  {
    _db.Reservations.Remove(reservation);
    await _db.SaveChangesAsync();
  }

  // Checks whether the room is available for the specified date and time. 
  public async Task<bool> IsRoomAvailableAsync (Reservation reservation)
  {
    return !await _db.Reservations
    .AnyAsync (room =>
      room.RoomId == reservation.RoomId && 
      room.ReservationDate == reservation.ReservationDate &&
      room.Id != reservation.Id &&
      reservation.StartTime < room.EndTime &&
      reservation.EndTime > room.StartTime);
  }

  public async Task<List<Reservation>> GetreservationByUserIdAsync(string userId)
  {
    return await _db.Reservations
    .Include(reservation => reservation.Room)
    .Where(reservation => reservation.UserId == userId)
    .ToListAsync();
    
  }


}


