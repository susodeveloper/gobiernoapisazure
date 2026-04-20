using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using PropertyRentalSystem.Api.Functions;
using PropertyRentalSystem.Application.DTOs;
using PropertyRentalSystem.Application.Services;

namespace PropertyRentalSystem.Api.Tests.Functions;

public class GetAllPropertiesFunctionTests
{
    private readonly Mock<IPropertyService> _serviceMock = new();
    private readonly GetAllPropertiesFunction _function;

    public GetAllPropertiesFunctionTests()
    {
        _function = new GetAllPropertiesFunction(
            _serviceMock.Object,
            NullLogger<GetAllPropertiesFunction>.Instance);
    }

    private static HttpRequest CreateRequest() => new DefaultHttpContext().Request;

    [Fact]
    public async Task Run_ReturnsOk_WithEmptyList_WhenNoPropertiesExist()
    {
        _serviceMock.Setup(s => s.GetAllPropertiesAsync()).ReturnsAsync([]);

        var result = await _function.Run(CreateRequest());

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Empty((IEnumerable<PropertyResponseDto>)ok.Value!);
    }

    [Fact]
    public async Task Run_ReturnsOk_WithAllProperties()
    {
        var properties = new List<PropertyResponseDto>
        {
            new() { Id = Guid.NewGuid(), Title = "Property One" },
            new() { Id = Guid.NewGuid(), Title = "Property Two" }
        };
        _serviceMock.Setup(s => s.GetAllPropertiesAsync()).ReturnsAsync(properties);

        var result = await _function.Run(CreateRequest());

        var ok = Assert.IsType<OkObjectResult>(result);
        var list = Assert.IsAssignableFrom<IEnumerable<PropertyResponseDto>>(ok.Value);
        Assert.Equal(2, list.Count());
    }

    [Fact]
    public async Task Run_ReturnsOkWithSingleProperty()
    {
        var property = new PropertyResponseDto { Id = Guid.NewGuid(), Title = "Single Property" };
        _serviceMock.Setup(s => s.GetAllPropertiesAsync()).ReturnsAsync([property]);

        var result = await _function.Run(CreateRequest());

        var ok = Assert.IsType<OkObjectResult>(result);
        var list = Assert.IsAssignableFrom<IEnumerable<PropertyResponseDto>>(ok.Value);
        Assert.Equal(property.Id, list.Single().Id);
    }
}
