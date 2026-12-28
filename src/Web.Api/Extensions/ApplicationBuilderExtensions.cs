using Scalar.AspNetCore;

namespace Web.Api.Extensions;

public static class ApplicationBuilderExtensions
{
    public static IApplicationBuilder UseOpenApiWithUi(this WebApplication app)
    {

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi().AllowAnonymous();
            app.MapScalarApiReference(options =>
            {
                options.WithTheme(ScalarTheme.Mars);
            }).AllowAnonymous();
            app.UseRequestContextLogging();
        }

        return app;
    }
}
