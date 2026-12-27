using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using NSubstitute;
using StudyBookingTool.Controllers;
using StudyBookingTool.DAL;
using StudyBookingTool.Models;
using StudyBookingTool.ViewModels;
using Attribute = StudyBookingTool.Models.Attribute;

namespace StudyBookingTool.Tests.Controllers;

/// <summary>
/// Unit tests for RoomController.
/// The repositories and the logger are replaced by NSubstitute mocks, so no database is used.
/// Naming: MethodUnderTest_Scenario_ExpectedResult
/// </summary>
public class RoomControllerTests
{
  private readonly IRoomRepository _roomRepository = Substitute.For<IRoomRepository>();
  private readonly IReservationRepository _reservationRepository = Substitute.For<IReservationRepository>();
  private readonly ILogger<RoomController> _logger = Substitute.For<ILogger<RoomController>>();
  private readonly RoomController _controller;

  // Dates relative to today so the tests never depend on when they are run.
  private static readonly DateTime Tomorrow = DateTime.Today.AddDays(1);
  private static readonly DateTime Yesterday = DateTime.Today.AddDays(-1);

  public RoomControllerTests()
  {
    _controller = new RoomController(_roomRepository, _reservationRepository, _logger);
  }

  private static List<Room> CreateRooms() => new List<Room>
  {
    new Room { RoomId = 1, BuildingId = 1, Area = "Pilestredet", RoomNumber = "A1", Capacity = 4 },
    new Room { RoomId = 2, BuildingId = 1, Area = "Pilestredet", RoomNumber = "A2", Capacity = 8 }
  };

  private static List<Building> CreateBuildings() => new List<Building>
  {
    new Building { Id = 1, Name = "Pilestredet 52" }
  };

  // ======================= POSITIVE TESTS =======================

  [Fact]
  //PT-01
  public async Task RoomBooking_WhenAreaIsSelected_ReturnsViewResultWithRoomsFromThatArea()
  {
    // Arrange
    _roomRepository.GetRoomsForAreaAsync("Pilestredet").Returns(CreateRooms());
    _roomRepository.GetBuildingsAsync("Pilestredet").Returns(CreateBuildings());
    _roomRepository.GetAllAreasAsync().Returns(new List<string> { "Kjeller", "Pilestredet" });

    // Act
    var result = await _controller.RoomBooking("Pilestredet");

    // Assert
    var viewResult = Assert.IsType<ViewResult>(result);
    var viewModel = Assert.IsAssignableFrom<RoomBookingViewModel>(viewResult.Model);
    Assert.Equal(2, viewModel.SearchResults.Count);
    Assert.All(viewModel.SearchResults, searchResult => Assert.True(searchResult.IsAvailable));
    Assert.Single(viewModel.Buildings);
    Assert.Equal(2, viewModel.AllAreas.Count);
    Assert.Equal("Pilestredet", viewModel.Area);
    Assert.False(viewModel.HasSearched);
  }

  [Fact]
  //PT-02
  public async Task SearchRoom_WhenRoomHasOverlappingReservation_MarksThatRoomAsUnavailable()
  {
    // Arrange: room 1 is booked 10:00-11:00, the search is for 10:30-11:30.
    _roomRepository.GetBuildingsAsync("Pilestredet").Returns(CreateBuildings());
    _roomRepository.GetAllAreasAsync().Returns(new List<string> { "Pilestredet" });
    _roomRepository.GetMatchingRoomsAsync("Pilestredet", null, null, 2, Arg.Any<List<int>?>()).Returns(CreateRooms());
    _roomRepository.GetBookedIdsAsync(Tomorrow, 630, 690, null).Returns(new List<int> { 1 });
    _roomRepository.GetAllAttributesAsync().Returns(new List<Attribute>());

    // Act
    var result = await _controller.SearchRoom(
      Tomorrow,
      TimeSpan.FromMinutes(630),
      TimeSpan.FromMinutes(690),
      "Pilestredet",
      null,
      2,
      null,
      null);

    // Assert
    var viewResult = Assert.IsType<ViewResult>(result);
    Assert.Equal("RoomBooking", viewResult.ViewName);
    var viewModel = Assert.IsAssignableFrom<RoomBookingViewModel>(viewResult.Model);
    Assert.True(viewModel.HasSearched);
    Assert.Equal(2, viewModel.SearchResults.Count);
    Assert.False(viewModel.SearchResults.Single(r => r.Room.RoomId == 1).IsAvailable);
    Assert.True(viewModel.SearchResults.Single(r => r.Room.RoomId == 2).IsAvailable);
  }

  [Fact]
  //PT-03
  public async Task GetBuildings_WhenAreaIsSelected_ReturnsJsonWithBuildingIdAndName()
  {
    // Arrange
    _roomRepository.GetBuildingsAsync("Pilestredet").Returns(CreateBuildings());

    // Act
    var result = await _controller.GetBuildings("Pilestredet");

    // Assert
    var jsonResult = Assert.IsType<JsonResult>(result);
    var json = JsonSerializer.Serialize(jsonResult.Value);
    Assert.Contains("Pilestredet 52", json);
  }

  // ======================= NEGATIVE TESTS =======================

  [Fact]
  //NT-01
  public async Task SearchRoom_WhenDateIsInThePast_ReturnsFormWithErrorAndDoesNotSearch()
  {
    // Arrange
    _roomRepository.GetBuildingsAsync("Pilestredet").Returns(CreateBuildings());
    _roomRepository.GetAllAreasAsync().Returns(new List<string> { "Pilestredet" });

    // Act
    var result = await _controller.SearchRoom(
      Yesterday,
      TimeSpan.FromMinutes(600),
      TimeSpan.FromMinutes(660),
      "Pilestredet",
      null,
      2,
      null,
      null);

    // Assert
    var viewResult = Assert.IsType<ViewResult>(result);
    Assert.Equal("RoomBooking", viewResult.ViewName);
    var viewModel = Assert.IsAssignableFrom<RoomBookingViewModel>(viewResult.Model);
    Assert.False(viewModel.HasSearched);
    Assert.Empty(viewModel.SearchResults);
    Assert.False(_controller.ModelState.IsValid);
    await _roomRepository.DidNotReceive().GetMatchingRoomsAsync(
      Arg.Any<string?>(), Arg.Any<int?>(), Arg.Any<string?>(), Arg.Any<int>(), Arg.Any<List<int>?>());
  }

  [Fact]
  //NT-02
  public async Task SearchRoomForUpdate_WhenReservationIdIsMissing_ReturnsBadRequest()
  {
    // Act
    var result = await _controller.SearchRoomForUpdate(
      Tomorrow,
      TimeSpan.FromMinutes(600),
      TimeSpan.FromMinutes(660),
      null,
      null,
      null,
      2,
      null,
      null);

    // Assert
    var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
    Assert.Equal("Reservation Id is required.", badRequestResult.Value);
    await _reservationRepository.DidNotReceive().GetReservationWithRoomAsync(Arg.Any<int>());
  }
}
