using Microsoft.AspNetCore.Mvc;
using StudyBookingTool.DAL;
using Attribute = StudyBookingTool.Models.Attribute;
using Microsoft.AspNetCore.Authorization;

namespace StudyBookingTool.Controllers;

// Requires the user to be logged in for every task in this controller. 
// Unauthenticated users are redirected to the login page. 
[Authorize (Roles = "Admin")] 
public class AttributeController : Controller
{
  private readonly IAttributeRepository _attributeRepository;
  private readonly ILogger<AttributeController> _logger;

  public AttributeController(IAttributeRepository attributeRepository, ILogger<AttributeController> logger)
  {
    _attributeRepository = attributeRepository;
    _logger = logger;
  }



  // Show all attributes
  public async Task<IActionResult> ReadAttribute()
  {
    try
    {
      var attributes = await _attributeRepository.GetAllAttributesAsync();
      return View(attributes);
    }
    catch (Exception e)
    {
      _logger.LogError(e, "[AttributeController] Attributes could not be retrieved from the database");
      return StatusCode(500);
    }
  }
    // Show the empty form
  [HttpGet]
  public IActionResult CreateAttribute()
  {
    return View();
  }



  // Handle the submitted form
  [HttpPost]
  public async Task<IActionResult> CreateAttribute([Bind("Description")] Attribute attribute)
  {
    try
    {
      if (string.IsNullOrWhiteSpace(attribute.Description))
      {
        ModelState.AddModelError("Description", "Description is required.");
      }
      else
      {
        attribute.Description = attribute.Description.Trim();

        if (await _attributeRepository.DescriptionExistsAsync(attribute))
        {
          ModelState.AddModelError("Description", $"An attribute called '{attribute.Description}' already exists.");
        }
      }

      // Invalid input, shows the form again with the messages and what the user typed
      if (!ModelState.IsValid)
      {
        _logger.LogWarning("[AttributeController] Attribute was rejected by validation when creating");
        return View(attribute);
      }

      await _attributeRepository.CreateAttributeAsync(attribute);
      _logger.LogInformation("[AttributeController] Attribute '{Description}' was created", attribute.Description);
      TempData["AttributeSuccessMessage"] = "Attribute created successfully!";

      return RedirectToAction(nameof(ReadAttribute));
    }
    catch (Exception e)
    {
      _logger.LogError(e, "[AttributeController] Attribute could not be created");
      return Problem("The attribute could not be created.");
    }
  }


    // Show the form filled with the existing attribute
  [HttpGet]
  public async Task<IActionResult> UpdateAttribute(int id)
  {
    try
    {
      var attribute = await _attributeRepository.GetAttributeByIdAsync(id);

      if (attribute == null)
      {
        _logger.LogError("[AttributeController] Attribute with id {AttributeId} was not found", id);
        return NotFound("Attribute not found.");
      }

      return View(attribute);
    }
    catch (Exception e)
    {
      _logger.LogError(e, "[AttributeController] Attribute {AttributeId} could not be loaded for editing", id);
      return Problem("The attribute could not be loaded.");
    }
  }



  // Handles the submitted form
  [HttpPost]
  public async Task<IActionResult> UpdateAttribute([Bind("Id,Description")] Attribute attribute)
  {
    try
    {
      var existingAttribute = await _attributeRepository.GetAttributeByIdAsync(attribute.Id);

      if (existingAttribute == null)
      {
        _logger.LogError("[AttributeController] Attribute with id {AttributeId} was not found when updating", attribute.Id);
        return NotFound("Attribute not found.");
      }

      if (string.IsNullOrWhiteSpace(attribute.Description))
      {
        ModelState.AddModelError("Description", "Description is required.");
      }
      else
      {
        attribute.Description = attribute.Description.Trim();

        if (await _attributeRepository.DescriptionExistsAsync(attribute))
        {
          ModelState.AddModelError("Description", $"An attribute called '{attribute.Description}' already exists.");
        }
      }

      if (!ModelState.IsValid)
      {
        _logger.LogWarning("[AttributeController] Attribute {AttributeId} was rejected by validation when updating", attribute.Id); 
        return View(attribute);
      }

      existingAttribute.Description = attribute.Description;
      await _attributeRepository.UpdateAttributeAsync(existingAttribute);
      _logger.LogInformation("[AttributeController] Attribute {AttributeId} was updated", attribute.Id);

      TempData["AttributeSuccessMessage"] = "Attribute updated successfully!";
      return RedirectToAction(nameof(ReadAttribute));
    }
    catch (Exception e)
    {
      _logger.LogError(e, "[AttributeController] Attribute {AttributeId} could not be updated", attribute.Id);
      return Problem("The attribute could not be updated.");
    }
  }


    // Show a page where the user confirms the deletion
  [HttpGet]
  public async Task<IActionResult> DeleteAttribute(int id)
  {
    try
    {
      var attribute = await _attributeRepository.GetAttributeByIdAsync(id);

      if (attribute == null)
      {
        _logger.LogError("[AttributeController] Attribute with id {AttributeId} was not found", id);
        return NotFound("Attribute not found.");
      }

      return View(attribute);
    }
    catch (Exception e)
    {
      _logger.LogError(e, "[AttributeController] Attribute {AttributeId} could not be loaded for deletion", id);
      return Problem("The attribute could not be loaded.");
    }
  }



  // Delete the attribute after the user has confirmed
  [HttpPost]
  public async Task<IActionResult> DeleteAttributeConfirmed(int id)
  {
    try
    {
      var attribute = await _attributeRepository.GetAttributeByIdAsync(id);

      if (attribute == null)
      {
        _logger.LogError("[AttributeController] Attribute with id {AttributeId} was not found when deleting", id);
        return NotFound("Attribute not found.");
      }

      await _attributeRepository.DeleteAttributeAsync(attribute);
      _logger.LogInformation("[AttributeController] Attribute {AttributeId} was deleted", id);

      TempData ["AttributeSuccessMessage"] = "Attribute deleted successfully!";

      return RedirectToAction(nameof(ReadAttribute));
    }
    catch (Exception e)
    {
      _logger.LogError(e, "[AttributeController] Attribute {AttributeId} could not be deleted", id);
      return Problem("The attribute could not be deleted.");
    }
  }
}