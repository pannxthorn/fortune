using System.Globalization;
using Serilog;

namespace Fortune.Api.Logging;

/// <summary>
/// Serilog writes structured logs to the console. Levels come from the "Serilog" section of appsettings.
/// </summary>
public static class LoggingSetup
{
    public static IServiceCollection AddStructuredLogging(this IServiceCollection services, IConfiguration configuration) =>
        services.AddSerilog((provider, logger) => logger
            .ReadFrom.Configuration(configuration)
            .ReadFrom.Services(provider)
            .Enrich.FromLogContext()
            .WriteTo.Console(formatProvider: CultureInfo.InvariantCulture));

    /// <summary>One log line per request with method, path, status code and duration.</summary>
    public static IApplicationBuilder UseRequestLogging(this IApplicationBuilder app) => app.UseSerilogRequestLogging();
}
