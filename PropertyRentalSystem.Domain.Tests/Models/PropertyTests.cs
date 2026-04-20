using PropertyRentalSystem.Domain.Models;

namespace PropertyRentalSystem.Domain.Tests.Models;

public class PropertyTests
{
    [Fact]
    public void Property_DefaultValues_AreCorrect()
    {
        var property = new Property();

        Assert.Equal(Guid.Empty, property.Id);
        Assert.Equal(string.Empty, property.Title);
        Assert.Equal(string.Empty, property.AddressLine);
        Assert.Equal(string.Empty, property.City);
        Assert.Equal(string.Empty, property.State);
        Assert.Equal(string.Empty, property.ZipCode);
        Assert.Equal(string.Empty, property.Country);
        Assert.Equal(0m, property.PricePerNight);
        Assert.Equal(0, property.MaxGuests);
        Assert.False(property.IsActive);
        Assert.Equal(default, property.CreatedAt);
        Assert.Equal(default, property.UpdatedAt);
    }

    [Fact]
    public void Property_CanSetAndGetAllProperties()
    {
        var id = Guid.NewGuid();
        var createdAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var updatedAt = new DateTime(2024, 6, 1, 0, 0, 0, DateTimeKind.Utc);

        var property = new Property
        {
            Id = id,
            Title = "Beach House",
            AddressLine = "123 Ocean Dr",
            City = "Miami",
            State = "FL",
            ZipCode = "33139",
            Country = "USA",
            PricePerNight = 150.50m,
            MaxGuests = 6,
            IsActive = true,
            CreatedAt = createdAt,
            UpdatedAt = updatedAt
        };

        Assert.Equal(id, property.Id);
        Assert.Equal("Beach House", property.Title);
        Assert.Equal("123 Ocean Dr", property.AddressLine);
        Assert.Equal("Miami", property.City);
        Assert.Equal("FL", property.State);
        Assert.Equal("33139", property.ZipCode);
        Assert.Equal("USA", property.Country);
        Assert.Equal(150.50m, property.PricePerNight);
        Assert.Equal(6, property.MaxGuests);
        Assert.True(property.IsActive);
        Assert.Equal(createdAt, property.CreatedAt);
        Assert.Equal(updatedAt, property.UpdatedAt);
    }

    [Fact]
    public void Property_IsActive_CanBeSetToFalse()
    {
        var property = new Property { IsActive = false };
        Assert.False(property.IsActive);
    }

    [Theory]
    [InlineData(0.01)]
    [InlineData(99.99)]
    [InlineData(1000)]
    public void Property_PricePerNight_AcceptsPositiveValues(decimal price)
    {
        var property = new Property { PricePerNight = price };
        Assert.Equal(price, property.PricePerNight);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(10)]
    [InlineData(100)]
    public void Property_MaxGuests_AcceptsPositiveValues(int guests)
    {
        var property = new Property { MaxGuests = guests };
        Assert.Equal(guests, property.MaxGuests);
    }
}
