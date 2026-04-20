using PropertyRentalSystem.Application.DTOs;

namespace PropertyRentalSystem.Application.Services;

public interface IPropertyService
{
    Task<IEnumerable<PropertyResponseDto>> GetAllPropertiesAsync();
    Task<PropertyResponseDto?> GetPropertyByIdAsync(Guid id);
    Task<PropertyResponseDto> CreatePropertyAsync(CreatePropertyDto dto);
    Task<PropertyResponseDto?> UpdatePropertyAsync(Guid id, UpdatePropertyDto dto);
    Task<bool> DeletePropertyAsync(Guid id);
}
