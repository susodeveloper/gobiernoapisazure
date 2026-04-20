using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using PropertyRentalSystem.Application.Services;

namespace PropertyRentalSystem.Api.Functions;

public class DeletePropertyFunction
{
    private readonly IPropertyService _service;
    private readonly ILogger<DeletePropertyFunction> _logger;

    public DeletePropertyFunction(IPropertyService service, ILogger<DeletePropertyFunction> logger)
    {
        _service = service;
        _logger = logger;
    }

    [Function(nameof(DeletePropertyFunction))]
    public async Task<IActionResult> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "properties/{id:guid}")] HttpRequest req,
        Guid id)
    {
        _logger.LogInformation("DeleteProperty: Request received for property {PropertyId}.", id);

        var deleted = await _service.DeletePropertyAsync(id);
        if (!deleted)
        {
            _logger.LogWarning("DeleteProperty: Property {PropertyId} not found. Returning 404.", id);
            return new NotFoundObjectResult(new { error = $"Property with id '{id}' was not found." });
        }

        _logger.LogInformation("DeleteProperty: Property {PropertyId} deleted successfully.", id);
        return new NoContentResult();
    }
}
