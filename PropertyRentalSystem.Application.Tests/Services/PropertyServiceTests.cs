using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using PropertyRentalSystem.Application.DTOs;
using PropertyRentalSystem.Application.Repositories;
using PropertyRentalSystem.Application.Services;
using PropertyRentalSystem.Domain.Models;

namespace PropertyRentalSystem.Application.Tests.Services;

public class PropertyServiceTests
{
    private readonly Mock<IPropertyRepository> _repositoryMock = new();
    private readonly PropertyService _service;

    public PropertyServiceTests()
    {
        _service = new PropertyService(_repositoryMock.Object, NullLogger<PropertyService>.Instance);
    }

    private static Property BuildProperty(Guid? id = null) => new()
    {
        Id = id ?? Guid.NewGuid(),
        Title = "Test Property",
        AddressLine = "123 Main St",
        City = "Springfield",
        State = "IL",
        ZipCode = "62701",
        Country = "USA",
        PricePerNight = 100m,
        MaxGuests = 4,
        IsActive = true,
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow
    };

    // ── GetAllPropertiesAsync ────────────────────────────────────────────────

    [Fact]
    public async Task GetAllPropertiesAsync_ReturnsEmpty_WhenNoPropertiesExist()
    {
        _repositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync([]);

        var result = await _service.GetAllPropertiesAsync();

        Assert.Empty(result);
    }

    [Fact]
    public async Task GetAllPropertiesAsync_ReturnsMappedDtos_WhenPropertiesExist()
    {
        var properties = new List<Property> { BuildProperty(), BuildProperty() };
        _repositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(properties);

        var result = (await _service.GetAllPropertiesAsync()).ToList();

        Assert.Equal(2, result.Count);
        Assert.Equal(properties[0].Id, result[0].Id);
        Assert.Equal(properties[0].Title, result[0].Title);
        Assert.Equal(properties[1].Id, result[1].Id);
    }

    [Fact]
    public async Task GetAllPropertiesAsync_MapsAllFields_Correctly()
    {
        var property = BuildProperty();
        _repositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync([property]);

        var result = (await _service.GetAllPropertiesAsync()).Single();

        Assert.Equal(property.Id, result.Id);
        Assert.Equal(property.Title, result.Title);
        Assert.Equal(property.AddressLine, result.AddressLine);
        Assert.Equal(property.City, result.City);
        Assert.Equal(property.State, result.State);
        Assert.Equal(property.ZipCode, result.ZipCode);
        Assert.Equal(property.Country, result.Country);
        Assert.Equal(property.PricePerNight, result.PricePerNight);
        Assert.Equal(property.MaxGuests, result.MaxGuests);
        Assert.Equal(property.IsActive, result.IsActive);
        Assert.Equal(property.CreatedAt, result.CreatedAt);
        Assert.Equal(property.UpdatedAt, result.UpdatedAt);
    }

    // ── GetPropertyByIdAsync ─────────────────────────────────────────────────

    [Fact]
    public async Task GetPropertyByIdAsync_ReturnsNull_WhenPropertyNotFound()
    {
        var id = Guid.NewGuid();
        _repositoryMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync((Property?)null);

        var result = await _service.GetPropertyByIdAsync(id);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetPropertyByIdAsync_ReturnsMappedDto_WhenPropertyExists()
    {
        var property = BuildProperty();
        _repositoryMock.Setup(r => r.GetByIdAsync(property.Id)).ReturnsAsync(property);

        var result = await _service.GetPropertyByIdAsync(property.Id);

        Assert.NotNull(result);
        Assert.Equal(property.Id, result.Id);
        Assert.Equal(property.Title, result.Title);
        Assert.Equal(property.PricePerNight, result.PricePerNight);
    }

    // ── CreatePropertyAsync ──────────────────────────────────────────────────

    [Fact]
    public async Task CreatePropertyAsync_ReturnsMappedDto_WithGeneratedId()
    {
        var dto = new CreatePropertyDto
        {
            Title = "New Property",
            AddressLine = "456 Elm St",
            City = "Chicago",
            State = "IL",
            ZipCode = "60601",
            Country = "USA",
            PricePerNight = 200m,
            MaxGuests = 2,
            IsActive = true
        };

        _repositoryMock
            .Setup(r => r.CreateAsync(It.IsAny<Property>()))
            .ReturnsAsync((Property p) => p);

        var result = await _service.CreatePropertyAsync(dto);

        Assert.NotNull(result);
        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal(dto.Title, result.Title);
        Assert.Equal(dto.AddressLine, result.AddressLine);
        Assert.Equal(dto.City, result.City);
        Assert.Equal(dto.PricePerNight, result.PricePerNight);
        Assert.Equal(dto.MaxGuests, result.MaxGuests);
        Assert.Equal(dto.IsActive, result.IsActive);
        _repositoryMock.Verify(r => r.CreateAsync(It.IsAny<Property>()), Times.Once);
    }

    [Fact]
    public async Task CreatePropertyAsync_SetsCreatedAtAndUpdatedAt()
    {
        var before = DateTime.UtcNow;
        var dto = new CreatePropertyDto
        {
            Title = "T", AddressLine = "A", City = "C",
            State = "S", ZipCode = "Z", Country = "U",
            PricePerNight = 1m, MaxGuests = 1
        };

        _repositoryMock
            .Setup(r => r.CreateAsync(It.IsAny<Property>()))
            .ReturnsAsync((Property p) => p);

        var result = await _service.CreatePropertyAsync(dto);
        var after = DateTime.UtcNow;

        Assert.InRange(result.CreatedAt, before, after);
        Assert.InRange(result.UpdatedAt, before, after);
    }

    // ── UpdatePropertyAsync ──────────────────────────────────────────────────

    [Fact]
    public async Task UpdatePropertyAsync_ReturnsNull_WhenPropertyNotFound()
    {
        var id = Guid.NewGuid();
        _repositoryMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync((Property?)null);

        var result = await _service.UpdatePropertyAsync(id, new UpdatePropertyDto());

        Assert.Null(result);
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Property>()), Times.Never);
    }

    [Fact]
    public async Task UpdatePropertyAsync_ReturnsUpdatedDto_WhenPropertyExists()
    {
        var property = BuildProperty();
        var dto = new UpdatePropertyDto
        {
            Title = "Updated Title",
            AddressLine = "789 Oak Ave",
            City = "Austin",
            State = "TX",
            ZipCode = "73301",
            Country = "USA",
            PricePerNight = 300m,
            MaxGuests = 8,
            IsActive = false
        };

        _repositoryMock.Setup(r => r.GetByIdAsync(property.Id)).ReturnsAsync(property);
        _repositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Property>()))
            .ReturnsAsync((Property p) => p);

        var result = await _service.UpdatePropertyAsync(property.Id, dto);

        Assert.NotNull(result);
        Assert.Equal(dto.Title, result.Title);
        Assert.Equal(dto.AddressLine, result.AddressLine);
        Assert.Equal(dto.City, result.City);
        Assert.Equal(dto.PricePerNight, result.PricePerNight);
        Assert.Equal(dto.MaxGuests, result.MaxGuests);
        Assert.Equal(dto.IsActive, result.IsActive);
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Property>()), Times.Once);
    }

    // ── DeletePropertyAsync ──────────────────────────────────────────────────

    [Fact]
    public async Task DeletePropertyAsync_ReturnsFalse_WhenPropertyNotFound()
    {
        var id = Guid.NewGuid();
        _repositoryMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync((Property?)null);

        var result = await _service.DeletePropertyAsync(id);

        Assert.False(result);
        _repositoryMock.Verify(r => r.DeleteAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task DeletePropertyAsync_ReturnsTrue_WhenPropertyDeleted()
    {
        var property = BuildProperty();
        _repositoryMock.Setup(r => r.GetByIdAsync(property.Id)).ReturnsAsync(property);
        _repositoryMock.Setup(r => r.DeleteAsync(property.Id)).Returns(Task.CompletedTask);

        var result = await _service.DeletePropertyAsync(property.Id);

        Assert.True(result);
        _repositoryMock.Verify(r => r.DeleteAsync(property.Id), Times.Once);
    }
}
