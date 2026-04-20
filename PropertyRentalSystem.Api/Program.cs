using FluentValidation;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PropertyRentalSystem.Application.Repositories;
using PropertyRentalSystem.Application.Services;
using PropertyRentalSystem.Application.Validators;
using PropertyRentalSystem.Persistence.Repositories;

var host = new HostBuilder()
    .ConfigureFunctionsWebApplication()
    .ConfigureServices(services =>
    {
        services.AddApplicationInsightsTelemetryWorkerService();
        services.ConfigureFunctionsApplicationInsights();

        services.AddSingleton<IPropertyRepository, InMemoryPropertyRepository>();
        services.AddScoped<IPropertyService, PropertyService>();

        services.AddValidatorsFromAssemblyContaining<CreatePropertyDtoValidator>();
    })
    .Build();

host.Run();
