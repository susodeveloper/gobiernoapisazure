using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using PropertyRentalSystem.Application.Services;

namespace PropertyRentalSystem.Api.Functions;

public class GetAllPropertiesFunction
{
    private readonly IPropertyService _service;
    private readonly ILogger<GetAllPropertiesFunction> _logger;

    public GetAllPropertiesFunction(IPropertyService service, ILogger<GetAllPropertiesFunction> logger)
    {
        _service = service;
        _logger = logger;
    }

    [Function(nameof(GetAllPropertiesFunction))]
    public async Task<IActionResult> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "properties")] HttpRequest req)
    {
        _logger.LogInformation("GetAllProperties: Request received.");

        var properties = await _service.GetAllPropertiesAsync();
        var list = properties.ToList();

        _logger.LogInformation("GetAllProperties: Returning {Count} properties.", list.Count);
        return new OkObjectResult(list);
    }
}
