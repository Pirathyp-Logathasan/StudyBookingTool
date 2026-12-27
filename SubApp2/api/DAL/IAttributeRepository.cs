using Attribute = StudyBookingTool.Models.Attribute;

namespace StudyBookingTool.DAL;

public interface IAttributeRepository
{
  // Get all attributes (for the list page)
  Task<List<Attribute>> GetAllAttributesAsync();

  // Get one attribute by its Id (it may not exist)
  Task<Attribute?> GetAttributeByIdAsync(string attributeId);

  // Save a new attribute
  Task CreateAttributeAsync(Attribute attribute);

  // Save changes to an existing attribute
  Task UpdateAttributeAsync(Attribute attribute);

  // Delete an attribute
  Task DeleteAttributeAsync(Attribute attribute);

  // Is another attribute already using this description?
  Task<bool> DescriptionExistsAsync(Attribute attribute);
}