using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using PropertyRentalSystem.Api.Functions;
using PropertyRentalSystem.Application.DTOs;
using PropertyRentalSystem.Application.Services;

namespace PropertyRentalSystem.Api.Tests.Functions;

public class GetPropertyByIdFunctionTests
{
    private readonly Mock<IPropertyService> _serviceMock = new();
    private readonly GetPropertyByIdFunction _function;

    public GetPropertyByIdFunctionTests()
    {
        _function = new GetPropertyByIdFunction(
            _serviceMock.Object,
            NullLogger<GetPropertyByIdFunction>.Instance);
    }

    private static HttpRequest CreateRequest() => new DefaultHttpContext().Request;

    [Fact]
    public async Task Run_ReturnsNotFound_WhenPropertyDoesNotExist()
    {
        var id = Guid.NewGuid();
        _serviceMock.Setup(s => s.GetPropertyByIdAsync(id)).ReturnsAsync((PropertyResponseDto?)null);

        var result = await _function.Run(CreateRequest(), id);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task Run_ReturnsOk_WithProperty_WhenPropertyExists()
    {
        var id = Guid.NewGuid();
        var dto = new PropertyResponseDto { Id = id, Title = "Test Property", City = "Miami" };
        _serviceMock.Setup(s => s.GetPropertyByIdAsync(id)).ReturnsAsync(dto);

        var result = await _function.Run(CreateRequest(), id);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(dto, ok.Value);
    }

    [Fact]
    public async Task Run_NotFoundResponse_ContainsErrorMessage()
    {
        var id = Guid.NewGuid();
        _serviceMock.Setup(s => s.GetPropertyByIdAsync(id)).ReturnsAsync((PropertyResponseDto?)null);

        var result = await _function.Run(CreateRequest(), id);

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.NotNull(notFound.Value);
    }
}
