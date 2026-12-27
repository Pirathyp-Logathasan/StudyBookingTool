using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Logging;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using StudyBookingTool.Controllers;
using StudyBookingTool.DAL;
using StudyBookingTool.Models;
using StudyBookingTool.ViewModels;
using Attribute = StudyBookingTool.Models.Attribute;

namespace StudyBookingTool.Tests.Controllers;

/// <summary>
/// Unit tests for ReservationController.
/// The repositories, the logger and the UserManager are replaced by NSubstitute mocks, so no database is used.
/// Naming: MethodUnderTest_Scenario_ExpectedResult
/// </summary>
public class ReservationControllerTests
{
  private readonly IReservationRepository _reservationRepository = Substitute.For<IReservationRepository>();
  private readonly IRoomRepository _roomRepository = Substitute.For<IRoomRepository>();
  private readonly ILogger<ReservationController> _logger = Substitute.For<ILogger<ReservationController>>();
  private readonly ReservationController _controller;

  // UserManager is a class (not an interface), so NSubstitute needs its 9 constructor arguments.
  private readonly UserManager<IdentityUser> _userManager = Substitute.For<UserManager<IdentityUser>>(
    Substitute.For<IUserStore<IdentityUser>>(), null, null, null, null, null, null, null, null);

  // Dates relative to today so the tests never depend on when they are run.
  private static readonly DateTime Tomorrow = DateTime.Today.AddDays(1);
  private static readonly DateTime Yesterday = DateTime.Today.AddDays(-1);

  // The user that is "logged in" in most tests.
  private const string TestUserId = "student-1";

  public ReservationControllerTests()
  {
    _controller = new ReservationController(_reservationRepository, _roomRepository, _logger, _userManager);

    // The controller uses TempData for success/error messages. Outside a real web request
    // TempData is null, so it has to be created here.
    _controller.TempData = new TempDataDictionary(
      new DefaultHttpContext(),
      Substitute.For<ITempDataProvider>());

    // By default the tests run as a logged-in student.
    SetUser(TestUserId, "Student");
  }

  // Makes the controller behave as if this user is logged in with these roles.
  // The controller reads User.IsInRole(...) and _userManager.GetUserId(User); without this
  // User is null in a unit test and the controller's catch block turns that into a 500.
  private void SetUser(string userId, params string[] roles)
  {
    var claims = new List<Claim> { new Claim(ClaimTypes.NameIdentifier, userId) };
    claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

    var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, "TestAuth"));

    _controller.ControllerContext = new ControllerContext
    {
      HttpContext = new DefaultHttpContext { User = principal }
    };

    _userManager.GetUserId(Arg.Any<ClaimsPrincipal>()).Returns(userId);
  }

  private static Room CreateRoom(int id = 1) => new Room
  {
    RoomId = id,
    BuildingId = 1,
    Area = "Pilestredet",
    RoomNumber = "A1",
    Capacity = 4
  };

  // Verifies that something was logged at the given level.
  private void AssertLogged(LogLevel level)
  {
    _logger.Received().Log(
      level,
      Arg.Any<EventId>(),
      Arg.Any<Arg.AnyType>(),
      Arg.Any<Exception?>(),
      Arg.Any<Func<Arg.AnyType, Exception?, string>>());
  }

  // ======================= POSITIVE TESTS =======================

  [Fact]
  //PT-04
  public async Task ReservationList_WhenStudentHasReservations_ReturnsViewResultWithOwnReservations()
  {
    // Arrange: a student only gets their own reservations
    var room = CreateRoom();
    var reservations = new List<Reservation>
    {
      new Reservation { Id = 1, UserId = TestUserId, RoomId = 1, ReservationDate = Tomorrow, StartTime = 600, EndTime = 660, Room = room },
      new Reservation { Id = 2, UserId = TestUserId, RoomId = 1, ReservationDate = Yesterday, StartTime = 600, EndTime = 660, Room = room }
    };
    _reservationRepository.GetreservationByUserIdAsync(TestUserId).Returns(reservations);

    // Act
    var result = await _controller.ReservationList();

    // Assert
    var viewResult = Assert.IsType<ViewResult>(result);
    var viewModels = Assert.IsAssignableFrom<IEnumerable<ReservationViewModel>>(viewResult.Model).ToList();
    Assert.Equal(2, viewModels.Count);
    Assert.Equal("Upcoming", viewModels[0].Status);
    Assert.True(viewModels[0].CanEdit);
    Assert.Equal("Previous", viewModels[1].Status);
    Assert.False(viewModels[1].CanEdit);
    await _reservationRepository.DidNotReceive().GetAllReservationsWithRoomAsync();
  }


  [Fact]
  //PT-05
  public async Task CreateReservation_WhenReservationIsValid_CreatesReservationAndRedirectsToList()
  {
    // Arrange
    var reservation = new Reservation { RoomId = 1, ReservationDate = Tomorrow, StartTime = 600, EndTime = 660 };
    _reservationRepository.IsRoomAvailableAsync(reservation).Returns(true);

    // Act
    var result = await _controller.CreateReservation(reservation);

    // Assert
    var redirectResult = Assert.IsType<RedirectToActionResult>(result);
    Assert.Equal(nameof(ReservationController.ReservationList), redirectResult.ActionName);
    await _reservationRepository.Received(1).CreateReservationAsync(reservation);
    Assert.Equal(TestUserId, reservation.UserId); // linked to the logged-in user

    var message = _controller.TempData["ReservationSuccessMessage"] as string;
    Assert.NotNull(message);
    Assert.Contains("successfully created", message);
  }

  [Fact]
  //PT-06
  public async Task CreateReservation_WhenReservationAlreadyExists_UpdatesExistingReservation()
  {
    // Arrange: the logged-in user owns the existing reservation
    var existing = new Reservation { Id = 1, UserId = TestUserId, RoomId = 1, ReservationDate = Tomorrow, StartTime = 600, EndTime = 660 };
    var edited = new Reservation { Id = 1, RoomId = 2, ReservationDate = Tomorrow, StartTime = 720, EndTime = 780 };
    _reservationRepository.IsRoomAvailableAsync(edited).Returns(true);
    _reservationRepository.GetReservationByIdAsync(1).Returns(existing);

    // Act
    var result = await _controller.CreateReservation(edited);

    // Assert
    var redirectResult = Assert.IsType<RedirectToActionResult>(result);
    Assert.Equal(nameof(ReservationController.ReservationList), redirectResult.ActionName);
    Assert.Equal(2, existing.RoomId);
    Assert.Equal(720, existing.StartTime);
    Assert.Equal(780, existing.EndTime);
    await _reservationRepository.Received(1).UpdateReservationAsync(existing);
    await _reservationRepository.DidNotReceive().CreateReservationAsync(Arg.Any<Reservation>());
  }

  [Fact]
  //PT-07
  public async Task DeleteConfirmed_WhenReservationExists_DeletesReservationAndRedirectsToList()
  {
    // Arrange: the logged-in user owns the reservation
    var reservation = new Reservation { Id = 5, UserId = TestUserId, RoomId = 1, ReservationDate = Tomorrow, StartTime = 600, EndTime = 660 };
    _reservationRepository.GetReservationByIdAsync(5).Returns(reservation);

    // Act
    var result = await _controller.DeleteConfirmed(5);

    // Assert
    var redirectResult = Assert.IsType<RedirectToActionResult>(result);
    Assert.Equal(nameof(ReservationController.ReservationList), redirectResult.ActionName);
    await _reservationRepository.Received(1).DeleteReservationAsync(reservation);
  }

  [Fact]
  //PT-08
  public async Task UpdateReservation_WhenReservationIsUpcoming_ReturnsViewResultWithViewModel()
  {
    // Arrange: the logged-in user owns the reservation
    var room = CreateRoom();
    var reservation = new Reservation { Id = 1, UserId = TestUserId, RoomId = 1, ReservationDate = Tomorrow, StartTime = 600, EndTime = 660, Room = room };
    var buildings = new List<Building> { new Building { Id = 1, Name = "Pilestredet 52" } };
    var areas = new List<string> { "Pilestredet" };
    _reservationRepository.GetReservationWithRoomAsync(1).Returns(reservation);
    _roomRepository.GetBuildingsAsync("Pilestredet").Returns(buildings);
    _roomRepository.GetAllAreasAsync().Returns(areas);
    _roomRepository.GetAllAttributesAsync().Returns(new List<Attribute>());

    // Act
    var result = await _controller.UpdateReservation(1);

    // Assert
    var viewResult = Assert.IsType<ViewResult>(result);
    var viewModel = Assert.IsAssignableFrom<ReservationViewModel>(viewResult.Model);
    Assert.Same(reservation, viewModel.ReservationDetail);
    Assert.Same(room, viewModel.RoomDetail);
    Assert.Equal(1, viewModel.BuildingId);
    Assert.Single(viewModel.Buildings);
    Assert.Equal(1, viewModel.SearchCriteria.ReservationId);
  }

  [Fact]
  //PT-09
  public async Task ReservationList_WhenUserIsAdmin_ReturnsAllReservationsAndAllowsEditing()
  {
    // Arrange: an admin gets every reservation and can edit all of them
    SetUser("admin-1", "Admin");
    var room = CreateRoom();
    var reservations = new List<Reservation>
    {
      new Reservation { Id = 1, UserId = "student-1", RoomId = 1, ReservationDate = Yesterday, StartTime = 600, EndTime = 660, Room = room }
    };
    _reservationRepository.GetAllReservationsWithRoomAsync().Returns(reservations);

    // Act
    var result = await _controller.ReservationList();

    // Assert
    var viewResult = Assert.IsType<ViewResult>(result);
    var viewModels = Assert.IsAssignableFrom<IEnumerable<ReservationViewModel>>(viewResult.Model).ToList();
    Assert.Single(viewModels);
    Assert.Equal("Previous", viewModels[0].Status);
    Assert.True(viewModels[0].CanEdit);
    await _reservationRepository.DidNotReceive().GetreservationByUserIdAsync(Arg.Any<string>());
  }

  // ======================= NEGATIVE TESTS =======================

  [Fact]
  //NT-03
  public async Task CreateReservation_WhenEndTimeIsBeforeStartTime_ReturnsCreateConfirmViewWithError()
  {
    // Arrange
    var room = CreateRoom();
    var reservation = new Reservation { RoomId = 1, ReservationDate = Tomorrow, StartTime = 700, EndTime = 600 };
    _roomRepository.GetRoomByIdAsync(1).Returns(room);

    // Act
    var result = await _controller.CreateReservation(reservation);

    // Assert
    var viewResult = Assert.IsType<ViewResult>(result);
    Assert.Equal("CreateConfirm", viewResult.ViewName);
    var viewModel = Assert.IsAssignableFrom<ReservationViewModel>(viewResult.Model);
    Assert.Same(reservation, viewModel.ReservationDetail);
    Assert.False(_controller.ModelState.IsValid);
    await _reservationRepository.DidNotReceive().CreateReservationAsync(Arg.Any<Reservation>());
  }

  [Fact]
  //NT-04
  public async Task CreateReservation_WhenRoomIsAlreadyBooked_ReturnsCreateConfirmViewWithError()
  {
    // Arrange
    var room = CreateRoom();
    var reservation = new Reservation { RoomId = 1, ReservationDate = Tomorrow, StartTime = 630, EndTime = 690 };
    _roomRepository.GetRoomByIdAsync(1).Returns(room);
    _reservationRepository.IsRoomAvailableAsync(reservation).Returns(false);

    // Act
    var result = await _controller.CreateReservation(reservation);

    // Assert
    var viewResult = Assert.IsType<ViewResult>(result);
    Assert.Equal("CreateConfirm", viewResult.ViewName);
    Assert.False(_controller.ModelState.IsValid);
    await _reservationRepository.DidNotReceive().CreateReservationAsync(Arg.Any<Reservation>());
  }

  [Fact]
  //NT-05
  public async Task CreateReservation_WhenDateIsInThePast_ReturnsCreateConfirmViewAndLogsWarning()
  {
    // Arrange
    var room = CreateRoom();
    var reservation = new Reservation { RoomId = 1, ReservationDate = Yesterday, StartTime = 600, EndTime = 660 };
    _roomRepository.GetRoomByIdAsync(1).Returns(room);
    _reservationRepository.IsRoomAvailableAsync(reservation).Returns(true);

    // Act
    var result = await _controller.CreateReservation(reservation);

    // Assert
    var viewResult = Assert.IsType<ViewResult>(result);
    Assert.Equal("CreateConfirm", viewResult.ViewName);
    Assert.False(_controller.ModelState.IsValid);
    await _reservationRepository.DidNotReceive().CreateReservationAsync(Arg.Any<Reservation>());
    AssertLogged(LogLevel.Warning);
  }

  [Fact]
  //NT-06
  public async Task CreateReservation_WhenRepositoryThrowsException_ReturnsProblemAndLogsError()
  {
    // Arrange: the repository simulates a failed save.
    var reservation = new Reservation { RoomId = 1, ReservationDate = Tomorrow, StartTime = 600, EndTime = 660 };
    _reservationRepository.IsRoomAvailableAsync(reservation).Returns(true);
    _reservationRepository.CreateReservationAsync(reservation).Throws(new Exception("Database failure"));

    // Act
    var result = await _controller.CreateReservation(reservation);

    // Assert
    var problem = Assert.IsType<ObjectResult>(result);
    Assert.Equal(500, problem.StatusCode);
    AssertLogged(LogLevel.Error);
  }

  [Fact]
  //NT-07
  public async Task DeleteConfirmed_WhenReservationDoesNotExist_ReturnsNotFoundAndLogsError()
  {
    // Arrange
    _reservationRepository.GetReservationByIdAsync(999).Returns((Reservation?)null);

    // Act
    var result = await _controller.DeleteConfirmed(999);

    // Assert
    Assert.IsType<NotFoundResult>(result);
    await _reservationRepository.DidNotReceive().DeleteReservationAsync(Arg.Any<Reservation>());
    AssertLogged(LogLevel.Error);
  }

  [Fact]
  //NT-08
  public async Task ReservationList_WhenRepositoryThrowsException_ReturnsStatusCode500AndLogsError()
  {
    // Arrange: run as admin so the controller actually calls the repository, which then fails.
    SetUser("admin-1", "Admin");
    _reservationRepository.GetAllReservationsWithRoomAsync().Throws(new Exception("Database failure"));

    // Act
    var result = await _controller.ReservationList();

    // Assert
    var statusCodeResult = Assert.IsType<StatusCodeResult>(result);
    Assert.Equal(500, statusCodeResult.StatusCode);
    AssertLogged(LogLevel.Error);
  }

  [Fact]
  //NT-09 
  public async Task DeleteConfirmed_WhenReservationBelongsToAnotherUser_ReturnsForbidAndDoesNotDelete()
  {
    // Arrange: the reservation belongs to someone else and the user is not an admin
    var reservation = new Reservation { Id = 5, UserId = "someone-else", RoomId = 1, ReservationDate = Tomorrow, StartTime = 600, EndTime = 660 };
    _reservationRepository.GetReservationByIdAsync(5).Returns(reservation);

    // Act
    var result = await _controller.DeleteConfirmed(5);

    // Assert
    Assert.IsType<ForbidResult>(result);
    await _reservationRepository.DidNotReceive().DeleteReservationAsync(Arg.Any<Reservation>());
  }

  [Fact]
  //NT-10 
  public async Task UpdateReservation_WhenReservationBelongsToAnotherUser_ReturnsForbid()
  {
    // Arrange: the reservation belongs to someone else and the user is not an admin
    var reservation = new Reservation { Id = 1, UserId = "someone-else", RoomId = 1, ReservationDate = Tomorrow, StartTime = 600, EndTime = 660, Room = CreateRoom() };
    _reservationRepository.GetReservationWithRoomAsync(1).Returns(reservation);

    // Act
    var result = await _controller.UpdateReservation(1);

    // Assert
    Assert.IsType<ForbidResult>(result);
  }
}