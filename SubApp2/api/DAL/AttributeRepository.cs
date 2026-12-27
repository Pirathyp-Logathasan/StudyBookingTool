using Microsoft.EntityFrameworkCore;
using Attribute = StudyBookingTool.Models.Attribute;

namespace StudyBookingTool.DAL;

public class AttributeRepository : IAttributeRepository
{
  private readonly StudyDbContext _db;

  public AttributeRepository(StudyDbContext db)
  {
    _db = db;
  }

  // Get all attributes, sorted by description
  public async Task<List<Attribute>> GetAllAttributesAsync()
  {
    return await _db.Attributes
      .OrderBy(attribute => attribute.Description)
      .ToListAsync();
  }

  // Get one attribute by its Id (null if it does not exist)
  public async Task<Attribute?> GetAttributeByIdAsync(string attributeId)
  {
    return await _db.Attributes
      .FirstOrDefaultAsync(attribute => attribute.Id == attributeId);
  }

  public async Task CreateAttributeAsync(Attribute attribute)
    {
    _db.Attributes.Add(attribute);
    await _db.SaveChangesAsync();
    }
  public async Task UpdateAttributeAsync(Attribute attribute)
    {
        _db.Attributes.Update(attribute);
        await _db.SaveChangesAsync();
    }
  public async Task DeleteAttributeAsync(Attribute attribute)
    {
        _db.Attributes.Remove(attribute);
        await _db.SaveChangesAsync();
    }
    // is another attribute already using this description
  public async Task<bool> DescriptionExistsAsync(Attribute attribute)
    {
        var description = attribute.Description?.Trim().ToLower(); //so descriptions matches, trim removes spaces and ToLower makes it tv and TV both match in case.

        return await _db.Attributes.AnyAsync(other =>
            other.Id != attribute.Id &&
            other.Description != null &&
            other.Description.ToLower() == description
        );
    }

}