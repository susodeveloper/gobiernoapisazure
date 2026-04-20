using System.Text;
using System.Text.Json;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using PropertyRentalSystem.Api.Functions;
using PropertyRentalSystem.Application.DTOs;
using PropertyRentalSystem.Application.Services;

namespace PropertyRentalSystem.Api.Tests.Functions;

public class CreatePropertyFunctionTests
{
    private readonly Mock<IPropertyService> _serviceMock = new();
    private readonly Mock<IValidator<CreatePropertyDto>> _validatorMock = new();
    private readonly CreatePropertyFunction _function;

    public CreatePropertyFunctionTests()
    {
        _function = new CreatePropertyFunction(
            _serviceMock.Object,
            _validatorMock.Object,
            NullLogger<CreatePropertyFunction>.Instance);
    }

    private static HttpRequest CreateJsonRequest(object body)
    {
        var context = new DefaultHttpContext();
        var json = JsonSerializer.Serialize(body);
        context.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes(json));
        context.Request.ContentType = "application/json";
        return context.Request;
    }

    private static HttpRequest CreateRawRequest(string rawBody)
    {
        var context = new DefaultHttpContext();
        context.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes(rawBody));
        return context.Request;
    }

    // ── Error paths ──────────────────────────────────────────────────────────

    [Fact]
    public async Task Run_ReturnsBadRequest_WhenBodyIsEmpty()
    {
        var result = await _function.Run(new DefaultHttpContext().Request);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Run_ReturnsBadRequest_WhenBodyIsInvalidJson()
    {
        var result = await _function.Run(CreateRawRequest("{not-valid-json"));

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Run_ReturnsBadRequest_WhenBodyDeserializesToNull()
    {
        var result = await _function.Run(CreateRawRequest("null"));

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Run_ReturnsBadRequest_WhenValidationFails()
    {
        var dto = new CreatePropertyDto { Title = "" };
        _validatorMock
            .Setup(v => v.ValidateAsync(It.IsAny<CreatePropertyDto>(), default))
            .ReturnsAsync(new ValidationResult([new ValidationFailure("Title", "Title is required.")]));

        var result = await _function.Run(CreateJsonRequest(dto));

        Assert.IsType<BadRequestObjectResult>(result);
    }

    // ── Success path ─────────────────────────────────────────────────────────

    [Fact]
    public async Task Run_ReturnsCreated_WhenRequestIsValid()
    {
        var dto = new CreatePropertyDto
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
        var responseDto = new PropertyResponseDto { Id = Guid.NewGuid(), Title = dto.Title };

        _validatorMock
            .Setup(v => v.ValidateAsync(It.IsAny<CreatePropertyDto>(), default))
            .ReturnsAsync(new ValidationResult());
        _serviceMock
            .Setup(s => s.CreatePropertyAsync(It.IsAny<CreatePropertyDto>()))
            .ReturnsAsync(responseDto);

        var result = await _function.Run(CreateJsonRequest(dto));

        var created = Assert.IsType<CreatedResult>(result);
        Assert.Equal(responseDto, created.Value);
        Assert.Contains(responseDto.Id.ToString(), created.Location!);
    }
}
