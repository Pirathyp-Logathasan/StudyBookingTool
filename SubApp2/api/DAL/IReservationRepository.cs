using StudyBookingTool.Models;

namespace StudyBookingTool.DAL;

public interface IReservationRepository
{
  // All reservations, sorted by date and start time
  Task<List<Reservation>> GetAllReservationsAsync();

  // The reservations owned by one user
  Task<List<Reservation>> GetReservationsByMailAsync(string mail);

  Task<Reservation?> GetReservationByIdAsync(string id);
  Task CreateReservationAsync(Reservation reservation);
  Task UpdateReservationAsync(Reservation reservation);
  Task DeleteReservationAsync(Reservation reservation);

  // True if no other reservation for the same room and date overlaps this one
  Task<bool> IsRoomAvailableAsync(Reservation reservation);
}
