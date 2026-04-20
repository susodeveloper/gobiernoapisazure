using System.Text.Json;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using PropertyRentalSystem.Application.DTOs;
using PropertyRentalSystem.Application.Services;

namespace PropertyRentalSystem.Api.Functions;

public class CreatePropertyFunction
{
    private readonly IPropertyService _service;
    private readonly IValidator<CreatePropertyDto> _validator;
    private readonly ILogger<CreatePropertyFunction> _logger;

    public CreatePropertyFunction(
        IPropertyService service,
        IValidator<CreatePropertyDto> validator,
        ILogger<CreatePropertyFunction> logger)
    {
        _service = service;
        _validator = validator;
        _logger = logger;
    }

    [Function(nameof(CreatePropertyFunction))]
    public async Task<IActionResult> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "properties")] HttpRequest req)
    {
        _logger.LogInformation("CreateProperty: Request received.");

        CreatePropertyDto? dto;
        try
        {
            dto = await JsonSerializer.DeserializeAsync<CreatePropertyDto>(
                req.Body,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
        catch (JsonException ex)
        {
            _logger.LogWarning(ex, "CreateProperty: Failed to deserialize request body.");
            return new BadRequestObjectResult(new { error = "Invalid JSON body." });
        }

        if (dto is null)
        {
            _logger.LogWarning("CreateProperty: Empty request body.");
            return new BadRequestObjectResult(new { error = "Request body is required." });
        }

        var validation = await _validator.ValidateAsync(dto);
        if (!validation.IsValid)
        {
            var errors = validation.Errors.Select(e => e.ErrorMessage);
            _logger.LogWarning("CreateProperty: Validation failed. Errors: {Errors}", string.Join("; ", errors));
            return new BadRequestObjectResult(new { errors });
        }

        var result = await _service.CreatePropertyAsync(dto);
        _logger.LogInformation("CreateProperty: Property {PropertyId} created successfully.", result.Id);
        return new CreatedResult($"/api/properties/{result.Id}", result);
    }
}
