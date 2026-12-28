using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.Net.Http.Headers;

namespace Fortune.Api.Cors;

/// <summary>
/// Lets the app call the API from its webview. Browsers block calls from any other origin.
/// </summary>
public static class CorsSetup
{
    /// <summary>
    /// The origins Tauri 2 serves the app from: http://tauri.localhost on Windows and Android,
    /// tauri://localhost on macOS, iOS and Linux.
    /// </summary>
    public static readonly IReadOnlyList<string> AppOrigins = ["http://tauri.localhost", "tauri://localhost"];

    /// <summary>The Angular dev server used by <c>npm start</c> and <c>npm run tauri dev</c>. Allowed in Development only.</summary>
    public const string DevServerOrigin = "http://localhost:4200";

    public static IServiceCollection AddAppCors(this IServiceCollection services)
    {
        services.AddCors();
        services.AddOptions<CorsOptions>().Configure<IHostEnvironment>((options, environment) =>
            options.AddDefaultPolicy(policy => policy
                .WithOrigins([.. AllowedOrigins(environment)])
                .WithMethods(HttpMethods.Get, HttpMethods.Post)
                .WithHeaders(HeaderNames.ContentType, HeaderNames.AcceptLanguage)

                // Content-Language is readable by default; Retry-After is needed to wait after a 429.
                .WithExposedHeaders(HeaderNames.ContentLanguage, HeaderNames.RetryAfter)));

        return services;
    }

    public static IReadOnlyList<string> AllowedOrigins(IHostEnvironment environment)
    {
        ArgumentNullException.ThrowIfNull(environment);

        return environment.IsDevelopment() ? [.. AppOrigins, DevServerOrigin] : AppOrigins;
    }
}
