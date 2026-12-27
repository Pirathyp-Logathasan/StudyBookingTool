using StudyBookingTool.Models;

namespace StudyBookingTool.DAL;

public interface IReservationRepository
{
  // Retrieves a reservation by its ID, including its associated room.
  Task <Reservation?> GetReservationWithRoomAsync(int reservationId);

  // Retrieves all reservations
  Task <List<Reservation>> GetAllReservationsWithRoomAsync();

  // Retrieves a reservation by its Id.
  Task <Reservation?> GetReservationByIdAsync(int reservationId);

  // Saves changes made to an existing reservation. 
  Task UpdateReservationAsync (Reservation reservation);

  // Create new reservation
  Task CreateReservationAsync (Reservation reservation);

  // Deletes reservation and saves the changes to the db. 
  Task DeleteReservationAsync(Reservation reservation);

  // Checks whether a room is available for the specified date and time.
  Task<bool> IsRoomAvailableAsync(Reservation reservation);

  Task<List<Reservation>> GetreservationByUserIdAsync(string userId);
}
  