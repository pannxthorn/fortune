using Scalar.AspNetCore;

namespace Fortune.Api.ApiDocs;

/// <summary>
/// The OpenAPI document (/openapi/v1.json) and the Scalar UI (/scalar). Mapped only in Development.
/// </summary>
public static class ApiDocsSetup
{
    public static IEndpointRouteBuilder MapApiDocsInDevelopment(this WebApplication app)
    {
        ArgumentNullException.ThrowIfNull(app);

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
        }

        return app;
    }
}
