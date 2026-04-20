using System.Text.Json;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using PropertyRentalSystem.Application.DTOs;
using PropertyRentalSystem.Application.Services;

namespace PropertyRentalSystem.Api.Functions;

public class UpdatePropertyFunction
{
    private readonly IPropertyService _service;
    private readonly IValidator<UpdatePropertyDto> _validator;
    private readonly ILogger<UpdatePropertyFunction> _logger;

    public UpdatePropertyFunction(
        IPropertyService service,
        IValidator<UpdatePropertyDto> validator,
        ILogger<UpdatePropertyFunction> logger)
    {
        _service = service;
        _validator = validator;
        _logger = logger;
    }

    [Function(nameof(UpdatePropertyFunction))]
    public async Task<IActionResult> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "properties/{id:guid}")] HttpRequest req,
        Guid id)
    {
        _logger.LogInformation("UpdateProperty: Request received for property {PropertyId}.", id);

        UpdatePropertyDto? dto;
        try
        {
            dto = await JsonSerializer.DeserializeAsync<UpdatePropertyDto>(
                req.Body,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
        catch (JsonException ex)
        {
            _logger.LogWarning(ex, "UpdateProperty: Failed to deserialize request body for property {PropertyId}.", id);
            return new BadRequestObjectResult(new { error = "Invalid JSON body." });
        }

        if (dto is null)
        {
            _logger.LogWarning("UpdateProperty: Empty request body for property {PropertyId}.", id);
            return new BadRequestObjectResult(new { error = "Request body is required." });
        }

        var validation = await _validator.ValidateAsync(dto);
        if (!validation.IsValid)
        {
            var errors = validation.Errors.Select(e => e.ErrorMessage);
            _logger.LogWarning("UpdateProperty: Validation failed for property {PropertyId}. Errors: {Errors}", id, string.Join("; ", errors));
            return new BadRequestObjectResult(new { errors });
        }

        var result = await _service.UpdatePropertyAsync(id, dto);
        if (result is null)
        {
            _logger.LogWarning("UpdateProperty: Property {PropertyId} not found. Returning 404.", id);
            return new NotFoundObjectResult(new { error = $"Property with id '{id}' was not found." });
        }

        _logger.LogInformation("UpdateProperty: Property {PropertyId} updated successfully.", id);
        return new OkObjectResult(result);
    }
}
