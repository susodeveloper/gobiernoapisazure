using PropertyRentalSystem.Application.DTOs;
using PropertyRentalSystem.Application.Validators;

namespace PropertyRentalSystem.Application.Tests.Validators;

public class CreatePropertyDtoValidatorTests
{
    private readonly CreatePropertyDtoValidator _validator = new();

    private static CreatePropertyDto ValidDto() => new()
    {
        Title = "Beach House",
        AddressLine = "123 Ocean Dr",
        City = "Miami",
        State = "FL",
        ZipCode = "33139",
        Country = "USA",
        PricePerNight = 150m,
        MaxGuests = 6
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
    [InlineData(-100)]
    public async Task PricePerNightZeroOrNegative_FailsValidation(decimal price)
    {
        var dto = ValidDto();
        dto.PricePerNight = price;

        var result = await _validator.ValidateAsync(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(dto.PricePerNight));
    }

    [Fact]
    public async Task PricePerNightPositive_PassesValidation()
    {
        var dto = ValidDto();
        dto.PricePerNight = 0.01m;

        var result = await _validator.ValidateAsync(dto);

        Assert.True(result.IsValid);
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

    [Fact]
    public async Task MaxGuestsPositive_PassesValidation()
    {
        var dto = ValidDto();
        dto.MaxGuests = 1;

        var result = await _validator.ValidateAsync(dto);

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task MultipleInvalidFields_ReturnsMultipleErrors()
    {
        var dto = new CreatePropertyDto
        {
            Title = "",
            AddressLine = "",
            City = "Miami",
            State = "FL",
            ZipCode = "33139",
            Country = "USA",
            PricePerNight = -5m,
            MaxGuests = 0
        };

        var result = await _validator.ValidateAsync(dto);

        Assert.False(result.IsValid);
        Assert.True(result.Errors.Count >= 4);
    }
}
