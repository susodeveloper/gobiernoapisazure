using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using PropertyRentalSystem.Application.Services;

namespace PropertyRentalSystem.Api.Functions;

public class GetPropertyByIdFunction
{
    private readonly IPropertyService _service;
    private readonly ILogger<GetPropertyByIdFunction> _logger;

    public GetPropertyByIdFunction(IPropertyService service, ILogger<GetPropertyByIdFunction> logger)
    {
        _service = service;
        _logger = logger;
    }

    [Function(nameof(GetPropertyByIdFunction))]
    public async Task<IActionResult> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "properties/{id:guid}")] HttpRequest req,
        Guid id)
    {
        _logger.LogInformation("GetPropertyById: Request received for property {PropertyId}.", id);

        var property = await _service.GetPropertyByIdAsync(id);
        if (property is null)
        {
            _logger.LogWarning("GetPropertyById: Property {PropertyId} not found. Returning 404.", id);
            return new NotFoundObjectResult(new { error = $"Property with id '{id}' was not found." });
        }

        _logger.LogInformation("GetPropertyById: Property {PropertyId} retrieved successfully.", id);
        return new OkObjectResult(property);
    }
}
