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

public class UpdatePropertyFunctionTests
{
    private readonly Mock<IPropertyService> _serviceMock = new();
    private readonly Mock<IValidator<UpdatePropertyDto>> _validatorMock = new();
    private readonly UpdatePropertyFunction _function;

    public UpdatePropertyFunctionTests()
    {
        _function = new UpdatePropertyFunction(
            _serviceMock.Object,
            _validatorMock.Object,
            NullLogger<UpdatePropertyFunction>.Instance);
    }

    private static HttpRequest CreateJsonRequest(object body)
    {
        var context = new DefaultHttpContext();
        var json = JsonSerializer.Serialize(body);
        context.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes(json));
        context.Request.ContentType = "application/json";
        return context.Request;
    }

    private static UpdatePropertyDto ValidUpdateDto() => new()
    {
        Title = "Updated Property",
        AddressLine = "789 Oak Ave",
        City = "Austin",
        State = "TX",
        ZipCode = "73301",
        Country = "USA",
        PricePerNight = 300m,
        MaxGuests = 8
    };

    // ── Error paths ──────────────────────────────────────────────────────────

    [Fact]
    public async Task Run_ReturnsBadRequest_WhenBodyIsInvalidJson()
    {
        var context = new DefaultHttpContext();
        context.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes("{not-valid-json"));

        var result = await _function.Run(context.Request, Guid.NewGuid());

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Run_ReturnsBadRequest_WhenBodyIsEmpty()
    {
        var result = await _function.Run(new DefaultHttpContext().Request, Guid.NewGuid());

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Run_ReturnsBadRequest_WhenValidationFails()
    {
        var dto = new UpdatePropertyDto { Title = "" };
        _validatorMock
            .Setup(v => v.ValidateAsync(It.IsAny<UpdatePropertyDto>(), default))
            .ReturnsAsync(new ValidationResult([new ValidationFailure("Title", "Title is required.")]));

        var result = await _function.Run(CreateJsonRequest(dto), Guid.NewGuid());

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Run_ReturnsNotFound_WhenPropertyDoesNotExist()
    {
        var id = Guid.NewGuid();
        _validatorMock
            .Setup(v => v.ValidateAsync(It.IsAny<UpdatePropertyDto>(), default))
            .ReturnsAsync(new ValidationResult());
        _serviceMock
            .Setup(s => s.UpdatePropertyAsync(id, It.IsAny<UpdatePropertyDto>()))
            .ReturnsAsync((PropertyResponseDto?)null);

        var result = await _function.Run(CreateJsonRequest(ValidUpdateDto()), id);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    // ── Success path ─────────────────────────────────────────────────────────

    [Fact]
    public async Task Run_ReturnsOk_WhenPropertyUpdatedSuccessfully()
    {
        var id = Guid.NewGuid();
        var dto = ValidUpdateDto();
        var responseDto = new PropertyResponseDto { Id = id, Title = dto.Title };

        _validatorMock
            .Setup(v => v.ValidateAsync(It.IsAny<UpdatePropertyDto>(), default))
            .ReturnsAsync(new ValidationResult());
        _serviceMock
            .Setup(s => s.UpdatePropertyAsync(id, It.IsAny<UpdatePropertyDto>()))
            .ReturnsAsync(responseDto);

        var result = await _function.Run(CreateJsonRequest(dto), id);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(responseDto, ok.Value);
    }
}
