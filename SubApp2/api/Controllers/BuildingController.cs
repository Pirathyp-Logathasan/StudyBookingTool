using Microsoft.AspNetCore.Mvc;
using StudyBookingTool.DAL;
using StudyBookingTool.DTOs;
using StudyBookingTool.Models;

namespace StudyBookingTool.Controllers;

[Route("api/building")]
public class BuildingController : ApiControllerBase
{
  private readonly IBuildingRepository _buildingRepository;
  private readonly ILogger<BuildingController> _logger;

  public BuildingController(IUserRepository userRepository, IBuildingRepository buildingRepository, ILogger<BuildingController> logger)
    : base(userRepository, logger)
  {
    _buildingRepository = buildingRepository;
    _logger = logger;
  }

  // GET: api/building/list
  [HttpGet("list")]
  public async Task<IActionResult> List()
  {
    try
    {
      var buildings = await _buildingRepository.GetAllBuildingsAsync();
      return Ok(buildings.Select(ToDto));
    }
    catch (Exception e)
    {
      _logger.LogError(e, "[BuildingController] Buildings could not be retrieved");
      return Fail(500, "Could not retrieve buildings.");
    }
  }

  // POST: api/building/create
  [HttpPost("create")]
  public async Task<IActionResult> Create(CreateBuildingRequest model)
  {
    

    try
    {
      var (_, authError) = await RequireAdminAsync(model.Token);
      if (authError != null) return authError;
      
      var error = BuildingError(model.Building?.Name, model.Building?.Address);
      if (error != null)
      {
        _logger.LogWarning("[BuildingController] Invalid building on create: {Error}", error);
        return Fail(400, error);
      }

      var building = new Building
      {
        Id = Guid.NewGuid().ToString(),
        Name = model.Building!.Name!.Trim(),
        Address = model.Building.Address?.Trim()
      };
      await _buildingRepository.CreateBuildingAsync(building);
      return StatusCode(201, ToDto(building));
    }
    catch (Exception e)
    {
      _logger.LogError(e, "[BuildingController] Building could not be created");
      return Fail(500, "The building could not be created.");
    }
  }

  // POST: api/building/update
  [HttpPost("update")]
  public async Task<IActionResult> Update(UpdateBuildingRequest model)
  {
    try
    {
      var (_, authError) = await RequireAdminAsync(model.Token);
      if (authError != null) return authError;
      
      var building = await _buildingRepository.GetBuildingByIdAsync(model.Id);
      if (building == null)
      {
        _logger.LogWarning("[BuildingController] No building to update with this ID: {Id}", model.Id);
        return Fail(404, "Building not found.");
      }

      var name = model.Building?.Name ?? building.Name;
      var address = model.Building?.Address ?? building.Address;
      var error = BuildingError(name, address);
      if (error != null) {
        _logger.LogWarning("[BuildingController] Invalid building on update: {Error}", error);
        return Fail(400, error);
      }

      building.Name = name.Trim();
      building.Address = address?.Trim();
      await _buildingRepository.UpdateBuildingAsync(building);
      return Ok(ToDto(building));
    }
    catch (Exception e)
    {
      _logger.LogError(e, "[BuildingController] Could not update building {Id}", model.Id);
      return Fail(500, "The building could not be updated.");
    }
  }

  // POST: api/building/delete
  [HttpPost("delete")]
  public async Task<IActionResult> Delete(IdRequest model)
  {
   

    try
    {
      var (_, authError) = await RequireAdminAsync(model.Token);
      if (authError != null) return authError;
      
      var building = await _buildingRepository.GetBuildingByIdAsync(model.Id);
      if (building == null) {
        _logger.LogWarning("[BuildingController] No building to delete with this id: {Id}", model.Id);
        return Fail(404, "Building not found.");
      }

      if (await _buildingRepository.HasRoomsAsync(model.Id))
      {
        _logger.LogWarning("[BuildingController] Tried to delete building {Id} which still has rooms", model.Id);
        return Fail(409, "Delete or move the rooms in this building first.");
      }

      await _buildingRepository.DeleteBuildingAsync(building);
      return NoContent();
    }
    catch (Exception e)
    {
      _logger.LogError(e, "[BuildingController] Could not delete building {Id}", model.Id);
      return Fail(500, "The building could not be deleted.");
    }
  }

  private static string? BuildingError(string? name, string? address)
  {
    if (!Validation.IsText(name)) return "Building name is required.";
    if (name!.Trim().Length > Validation.MaxTextLength) return $"Building name can not be longer than {Validation.MaxTextLength} characters.";
    return null;
  }

  private static BuildingDto ToDto(Building building) => new()
  {
    Id = building.Id,
    Name = building.Name,
    Address = building.Address
  };
}
