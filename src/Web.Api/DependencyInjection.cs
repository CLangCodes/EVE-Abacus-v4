using Microsoft.Extensions.Diagnostics.HealthChecks;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api;

public static class DependencyInjection
{
    public static IServiceCollection AddPresentation(this IServiceCollection services)
    {
        services.AddHealthChecks()
            .AddCheck("version", () => HealthCheckResult.Healthy(
            description: "This is the current version of the API, as defined in Directory.Build.props",
            data: new Dictionary<string, object> { ["version"] = AppVersion.Value }));

        services.AddEndpointsApiExplorer();

        // REMARK: If you want to use Controllers, you'll need this.
        services.AddOpenApiWithAuth();
        services.AddControllers();

        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();

        return services;
    }
}
