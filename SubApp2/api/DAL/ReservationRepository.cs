using Microsoft.EntityFrameworkCore;
using StudyBookingTool.Models;

namespace StudyBookingTool.DAL;

public class ReservationRepository : IReservationRepository
{
  private readonly StudyDbContext _db;

  public ReservationRepository(StudyDbContext db)
  {
    _db = db;
  }

  public async Task<List<Reservation>> GetAllReservationsAsync()
  {
    return await _db.Reservations
      .OrderBy(r => r.Date)
      .ThenBy(r => r.StartTime)
      .ToListAsync();
  }

  public async Task<List<Reservation>> GetReservationsByMailAsync(string mail)
  {
    return await _db.Reservations
      .Where(r => r.Mail == mail)
      .OrderBy(r => r.Date)
      .ThenBy(r => r.StartTime)
      .ToListAsync();
  }

  public async Task<Reservation?> GetReservationByIdAsync(string id)
  {
    return await _db.Reservations.FirstOrDefaultAsync(r => r.Id == id);
  }

  public async Task CreateReservationAsync(Reservation reservation)
  {
    _db.Reservations.Add(reservation);
    await _db.SaveChangesAsync();
  }

  public async Task UpdateReservationAsync(Reservation reservation)
  {
    _db.Reservations.Update(reservation);
    await _db.SaveChangesAsync();
  }

  public async Task DeleteReservationAsync(Reservation reservation)
  {
    _db.Reservations.Remove(reservation);
    await _db.SaveChangesAsync();
  }

  // Same room and date, and each booking starts before the other ends.
  public async Task<bool> IsRoomAvailableAsync(Reservation reservation)
  {
    return !await _db.Reservations.AnyAsync(other =>
      other.Id != reservation.Id &&
      other.RoomId == reservation.RoomId &&
      other.Date == reservation.Date &&
      other.StartTime < reservation.EndTime &&
      other.EndTime > reservation.StartTime);
  }
}
