using Microsoft.Extensions.Logging;
using PropertyRentalSystem.Application.DTOs;
using PropertyRentalSystem.Application.Repositories;
using PropertyRentalSystem.Domain.Models;

namespace PropertyRentalSystem.Application.Services;

public class PropertyService : IPropertyService
{
    private readonly IPropertyRepository _repository;
    private readonly ILogger<PropertyService> _logger;

    public PropertyService(IPropertyRepository repository, ILogger<PropertyService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<IEnumerable<PropertyResponseDto>> GetAllPropertiesAsync()
    {
        _logger.LogInformation("PropertyService: Retrieving all properties.");
        var properties = await _repository.GetAllAsync();
        var result = properties.Select(MapToResponseDto).ToList();
        _logger.LogInformation("PropertyService: Retrieved {Count} properties.", result.Count);
        return result;
    }

    public async Task<PropertyResponseDto?> GetPropertyByIdAsync(Guid id)
    {
        _logger.LogInformation("PropertyService: Looking up property {PropertyId}.", id);
        var property = await _repository.GetByIdAsync(id);
        if (property is null)
        {
            _logger.LogWarning("PropertyService: Property {PropertyId} does not exist.", id);
            return null;
        }
        _logger.LogInformation("PropertyService: Property {PropertyId} found.", id);
        return MapToResponseDto(property);
    }

    public async Task<PropertyResponseDto> CreatePropertyAsync(CreatePropertyDto dto)
    {
        _logger.LogInformation("PropertyService: Creating new property with title '{Title}'.", dto.Title);

        var property = new Property
        {
            Id = Guid.NewGuid(),
            Title = dto.Title,
            AddressLine = dto.AddressLine,
            City = dto.City,
            State = dto.State,
            ZipCode = dto.ZipCode,
            Country = dto.Country,
            PricePerNight = dto.PricePerNight,
            MaxGuests = dto.MaxGuests,
            IsActive = dto.IsActive,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _repository.CreateAsync(property);
        _logger.LogInformation("PropertyService: Property {PropertyId} created successfully.", property.Id);
        return MapToResponseDto(property);
    }

    public async Task<PropertyResponseDto?> UpdatePropertyAsync(Guid id, UpdatePropertyDto dto)
    {
        _logger.LogInformation("PropertyService: Attempting to update property {PropertyId}.", id);

        var existing = await _repository.GetByIdAsync(id);
        if (existing is null)
        {
            _logger.LogWarning("PropertyService: Property {PropertyId} not found for update.", id);
            return null;
        }

        existing.Title = dto.Title;
        existing.AddressLine = dto.AddressLine;
        existing.City = dto.City;
        existing.State = dto.State;
        existing.ZipCode = dto.ZipCode;
        existing.Country = dto.Country;
        existing.PricePerNight = dto.PricePerNight;
        existing.MaxGuests = dto.MaxGuests;
        existing.IsActive = dto.IsActive;
        existing.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(existing);
        _logger.LogInformation("PropertyService: Property {PropertyId} updated successfully.", id);
        return MapToResponseDto(existing);
    }

    public async Task<bool> DeletePropertyAsync(Guid id)
    {
        _logger.LogInformation("PropertyService: Attempting to delete property {PropertyId}.", id);

        var existing = await _repository.GetByIdAsync(id);
        if (existing is null)
        {
            _logger.LogWarning("PropertyService: Property {PropertyId} not found for deletion.", id);
            return false;
        }

        await _repository.DeleteAsync(id);
        _logger.LogInformation("PropertyService: Property {PropertyId} deleted successfully.", id);
        return true;
    }

    private static PropertyResponseDto MapToResponseDto(Property property) => new()
    {
        Id = property.Id,
        Title = property.Title,
        AddressLine = property.AddressLine,
        City = property.City,
        State = property.State,
        ZipCode = property.ZipCode,
        Country = property.Country,
        PricePerNight = property.PricePerNight,
        MaxGuests = property.MaxGuests,
        IsActive = property.IsActive,
        CreatedAt = property.CreatedAt,
        UpdatedAt = property.UpdatedAt
    };
}
