using PropertyRentalSystem.Application.DTOs;
using PropertyRentalSystem.Application.Validators;

namespace PropertyRentalSystem.Application.Tests.Validators;

public class UpdatePropertyDtoValidatorTests
{
    private readonly UpdatePropertyDtoValidator _validator = new();

    private static UpdatePropertyDto ValidDto() => new()
    {
        Title = "Mountain Cabin",
        AddressLine = "456 Pine Rd",
        City = "Denver",
        State = "CO",
        ZipCode = "80201",
        Country = "USA",
        PricePerNight = 200m,
        MaxGuests = 8,
        IsActive = true
    };

    [Fact]
    public async Task ValidDto_PassesValidation()
    {
        var result = await _validator.ValidateAsync(ValidDto());
        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task EmptyTitle_FailsValidation(string title)
    {
        var dto = ValidDto();
        dto.Title = title;

        var result = await _validator.ValidateAsync(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(dto.Title));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task EmptyAddressLine_FailsValidation(string addressLine)
    {
        var dto = ValidDto();
        dto.AddressLine = addressLine;

        var result = await _validator.ValidateAsync(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(dto.AddressLine));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task EmptyCity_FailsValidation(string city)
    {
        var dto = ValidDto();
        dto.City = city;

        var result = await _validator.ValidateAsync(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(dto.City));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task EmptyState_FailsValidation(string state)
    {
        var dto = ValidDto();
        dto.State = state;

        var result = await _validator.ValidateAsync(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(dto.State));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task EmptyZipCode_FailsValidation(string zipCode)
    {
        var dto = ValidDto();
        dto.ZipCode = zipCode;

        var result = await _validator.ValidateAsync(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(dto.ZipCode));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task EmptyCountry_FailsValidation(string country)
    {
        var dto = ValidDto();
        dto.Country = country;

        var result = await _validator.ValidateAsync(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(dto.Country));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-500)]
    public async Task PricePerNightZeroOrNegative_FailsValidation(decimal price)
    {
        var dto = ValidDto();
        dto.PricePerNight = price;

        var result = await _validator.ValidateAsync(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(dto.PricePerNight));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task MaxGuestsZeroOrNegative_FailsValidation(int maxGuests)
    {
        var dto = ValidDto();
        dto.MaxGuests = maxGuests;

        var result = await _validator.ValidateAsync(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(dto.MaxGuests));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task IsActive_AnyBooleanValue_PassesValidation(bool isActive)
    {
        var dto = ValidDto();
        dto.IsActive = isActive;

        var result = await _validator.ValidateAsync(dto);

        Assert.True(result.IsValid);
    }
}
