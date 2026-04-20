using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using PropertyRentalSystem.Api.Functions;
using PropertyRentalSystem.Application.Services;

namespace PropertyRentalSystem.Api.Tests.Functions;

public class DeletePropertyFunctionTests
{
    private readonly Mock<IPropertyService> _serviceMock = new();
    private readonly DeletePropertyFunction _function;

    public DeletePropertyFunctionTests()
    {
        _function = new DeletePropertyFunction(
            _serviceMock.Object,
            NullLogger<DeletePropertyFunction>.Instance);
    }

    private static HttpRequest CreateRequest() => new DefaultHttpContext().Request;

    [Fact]
    public async Task Run_ReturnsNotFound_WhenPropertyDoesNotExist()
    {
        var id = Guid.NewGuid();
        _serviceMock.Setup(s => s.DeletePropertyAsync(id)).ReturnsAsync(false);

        var result = await _function.Run(CreateRequest(), id);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task Run_ReturnsNoContent_WhenPropertyDeletedSuccessfully()
    {
        var id = Guid.NewGuid();
        _serviceMock.Setup(s => s.DeletePropertyAsync(id)).ReturnsAsync(true);

        var result = await _function.Run(CreateRequest(), id);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Run_NotFoundResponse_ContainsErrorMessage()
    {
        var id = Guid.NewGuid();
        _serviceMock.Setup(s => s.DeletePropertyAsync(id)).ReturnsAsync(false);

        var result = await _function.Run(CreateRequest(), id);

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.NotNull(notFound.Value);
    }

    [Fact]
    public async Task Run_CallsServiceWithCorrectId()
    {
        var id = Guid.NewGuid();
        _serviceMock.Setup(s => s.DeletePropertyAsync(id)).ReturnsAsync(true);

        await _function.Run(CreateRequest(), id);

        _serviceMock.Verify(s => s.DeletePropertyAsync(id), Times.Once);
    }
}
