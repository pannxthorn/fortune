using Fortune.Api.ApiDocs;
using Fortune.Api.Errors;
using Fortune.Api.Localization;
using Fortune.Api.Logging;
using Fortune.Api.RateLimiting;
using Fortune.Application;
using Fortune.Application.Common.Behaviors;
using Mediator;

namespace Fortune.Api;

/// <summary>
/// The shared request pipeline that every endpoint goes through. Program.cs adds the database and endpoints on top.
/// </summary>
public static class ApiPipeline
{
    public static IServiceCollection AddApiPipeline(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddStructuredLogging(configuration);
        services.AddProblemDetailsForAllErrors();
        services.AddLanguageSelection();
        services.AddClientRateLimiting(configuration);
        services.AddOpenApi();

        // Scoped, because handlers use the scoped IAppDbContext. Behaviours run in the order listed.
        services.AddMediator((MediatorOptions options) =>
        {
            options.ServiceLifetime = ServiceLifetime.Scoped;
            options.Assemblies = [typeof(ApplicationAssembly)];
            options.PipelineBehaviors = [typeof(LoggingBehavior<,>), typeof(ValidationBehavior<,>)];
        });

        return services;
    }

    /// <summary>The order matters: each middleware only sees what the ones after it produce.</summary>
    public static WebApplication UseApiPipeline(this WebApplication app)
    {
        ArgumentNullException.ThrowIfNull(app);

        app.UseRequestLogging();
        app.UseProblemDetailsForAllErrors();
        app.UseLanguageSelection();
        app.UseRateLimiter();
        app.MapApiDocsInDevelopment();

        return app;
    }
}
