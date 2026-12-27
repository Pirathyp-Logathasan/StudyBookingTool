using Microsoft.AspNetCore.Mvc;
using StudyBookingTool.DAL;
using StudyBookingTool.DTOs;
using Attribute = StudyBookingTool.Models.Attribute;

namespace StudyBookingTool.Controllers;

// Listing and searching is open to everyone. Create, update and delete require an admin token.
[Route("api/attribute")]
public class AttributeController : ApiControllerBase
{
  private readonly IAttributeRepository _attributeRepository;
  private readonly ILogger<AttributeController> _logger;

  public AttributeController(IUserRepository userRepository, IAttributeRepository attributeRepository, ILogger<AttributeController> logger)
    : base(userRepository, logger)
  {
    _attributeRepository = attributeRepository;
    _logger = logger;
  }

  // GET: api/attribute/list
  [HttpGet("list")]
  public async Task<IActionResult> List()
  {
    try
    {
      var attributes = await _attributeRepository.GetAllAttributesAsync();
      return Ok(attributes.Select(ToDto));
    }
    catch (Exception e)
    {
      _logger.LogError(e, "[AttributeController] Attributes could not be retrieved");
      return Fail(500, "Could not retrieve attributes.");
    }
  }

  // POST: api/attribute/query
  // Every word in the query must be part of the description. Empty query returns all attributes.
  [HttpPost("query")]
  public async Task<IActionResult> Query(QueryRequest model)
  {
    if (model.Query == null) return Fail(400, "Query must be text.");

    try
    {
      var words = model.Query.ToLowerInvariant().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
      var attributes = await _attributeRepository.GetAllAttributesAsync();
      var matches = attributes.Where(attribute =>
      {
        var text = $"{attribute.Id} {attribute.Description}".ToLowerInvariant();
        return words.All(text.Contains);
      });
      return Ok(matches.Select(ToDto));
    }
    catch (Exception e)
    {
      _logger.LogError(e, "[AttributeController] Attributes could not be searched");
      return Fail(500, "Could not search attributes.");
    }
  }

  // POST: api/attribute/create
  [HttpPost("create")]
  public async Task<IActionResult> Create(CreateAttributeRequest model)
  {
  try
    {
      var (_, authError) = await RequireAdminAsync(model.Token);
      if (authError != null) return authError;
      
      var input = model.Attribute;
      if (input == null || !Validation.IsText(input.Description))
      {
        _logger.LogWarning("[AttributeController] Can Not create a new attribute Without a Description");
        return Fail(400, "Description is required.");
      }
      if (input.Description.Trim().Length > Validation.MaxTextLength) 
      {
        _logger.LogWarning("[AttributeController] The description was too long");
        return Fail(400, $"Description can not be longer than {Validation.MaxTextLength} characters.");
      }

      var attribute = new Attribute
      {
        Id = Validation.IsText(input.Id) ? input.Id.Trim() : Guid.NewGuid().ToString(),
        Description = input.Description.Trim()
      };

      if (await _attributeRepository.GetAttributeByIdAsync(attribute.Id) != null)
      {
        _logger.LogWarning("[AttributeController] An attribute with this id already exists: {Id}", attribute.Id);
        return Fail(409, "An attribute with this id already exists.");
      }
      if (await _attributeRepository.DescriptionExistsAsync(attribute))
      {
        _logger.LogWarning("[AttributeController] A Attribute with this Description already exists: {Description}", attribute.Description);
        return Fail(409, $"An attribute called '{attribute.Description}' already exists.");
      }

      await _attributeRepository.CreateAttributeAsync(attribute);
      return StatusCode(201, ToDto(attribute));
    }
    catch (Exception e)
    {
      _logger.LogError(e, "[AttributeController] Attribute could not be created");
      return Fail(500, "The attribute could not be created.");
    }
  }

  // POST: api/attribute/update
  [HttpPost("update")]
  public async Task<IActionResult> Update(UpdateAttributeRequest model)
  {
    try
    {
      var (_, authError) = await RequireAdminAsync(model.Token);
      if (authError != null) return authError;
      
      var existingAttribute = await _attributeRepository.GetAttributeByIdAsync(model.Id);
      if (existingAttribute == null)
      {
        _logger.LogWarning("[AttributeController] There is no attribute to update with this ID: {Id}", model.Id);
        return Fail(404, "Attribute not found.");
      }

      var description = model.Attribute?.Description ?? existingAttribute.Description;
      if (!Validation.IsText(description))
      {
        _logger.LogWarning("[AttributeController] To Update the Attribute a Description is Requiered");
        return Fail(400, "Description is required.");
      }
      if (description!.Trim().Length > Validation.MaxTextLength)
      {
        _logger.LogWarning("[AttributeController] The description was too long");
        return Fail(400, $"Description can not be longer than {Validation.MaxTextLength} characters.");
      }

      var updatedAttribute = new Attribute { Id = model.Id, Description = description!.Trim() };
      if (await _attributeRepository.DescriptionExistsAsync(updatedAttribute))
      {
        _logger.LogWarning("[AttributeController] A Attribute with this Description already exists: {Description}", updatedAttribute.Description);
        return Fail(409, $"An attribute called '{updatedAttribute.Description}' already exists.");
      }

      existingAttribute.Description = updatedAttribute.Description;
      await _attributeRepository.UpdateAttributeAsync(existingAttribute);
      _logger.LogInformation("Attribute {Id} was updated", model.Id);
      return Ok(ToDto(existingAttribute));
    }
    catch (Exception e)
    {
      _logger.LogError(e, "[AttributeController] Could not update attribute {Id}", model.Id);
      return Fail(500, "The attribute could not be updated.");
    }
  }

  // POST: api/attribute/delete
  // Also removes the attribute from every room that has it.
  [HttpPost("delete")]
  public async Task<IActionResult> Delete(IdRequest model)
  {
    

    try
    {
      var (_, authError) = await RequireAdminAsync(model.Token);
      if (authError != null) return authError;

      var attribute = await _attributeRepository.GetAttributeByIdAsync(model.Id);
      if (attribute == null)
      {
        _logger.LogWarning("[AttributeController] No attribute to delete with this ID: {Id}", model.Id);
        return Fail(404, "Attribute not found.");
      }

      await _attributeRepository.DeleteAttributeAsync(attribute);
      _logger.LogInformation("Attribute {Id} was deleted", model.Id);
      return Ok(ToDto(attribute));
    }
    catch (Exception e)
    {
      _logger.LogError(e, "[AttributeController] Could not delete attribute {Id}", model.Id);
      return Fail(500, "The attribute could not be deleted.");
    }
  }

  private static AttributeDto ToDto(Attribute attribute) => new()
  {
    Id = attribute.Id,
    Description = attribute.Description ?? string.Empty
  };
}
