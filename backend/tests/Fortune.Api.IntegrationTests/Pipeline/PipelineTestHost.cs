using Fortune.Api.Errors;
using Fortune.Api.Localization;
using Fortune.Api.RateLimiting;
using Fortune.Domain.Common;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace Fortune.Api.IntegrationTests.Pipeline;

/// <summary>
/// Runs the real API pipeline (<see cref="ApiPipeline"/>) in memory with test-only endpoints, so each kind of
/// error can be produced on purpose. It needs no database, because the pipeline does not use one.
/// </summary>
internal sealed class PipelineTestHost : IAsyncDisposable
{
    public const string Thrown = "/test/throws";
    public const string LanguageEcho = "/test/language";
    public const string AuthLimited = "/test/auth";
    public const string JsonBody = "/test/body";

    private readonly WebApplication _app;

    private PipelineTestHost(WebApplication app)
    {
        _app = app;
    }

    public static string FailurePath(ErrorType type) => $"/test/failure/{type}";

    public static async Task<PipelineTestHost> StartAsync(
        IEnumerable<KeyValuePair<string, string?>>? settings = null,
        string environment = "Production")
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = environment });
        builder.WebHost.UseTestServer();
        builder.Configuration.AddInMemoryCollection(settings ?? []);
        builder.Services.AddApiPipeline(builder.Configuration);

        // Mediator registers every handler of the Application assembly, but this host has no database or module
        // services, so Development's check that all of them can be built would fail. FortuneApiFactory runs the
        // real app in Development, where that check still applies.
        builder.Host.UseDefaultServiceProvider(options => options.ValidateOnBuild = false);

        var app = builder.Build();
        app.UseApiPipeline();
        MapTestEndpoints(app);
        await app.StartAsync();

        return new PipelineTestHost(app);
    }

    public HttpClient CreateClient() => _app.GetTestClient();

    public ValueTask DisposeAsync() => _app.DisposeAsync();

    private static void MapTestEndpoints(WebApplication app)
    {
        app.MapGet(Thrown, IResult () => throw new InvalidOperationException("secret connection string"));
        app.MapGet(LanguageEcho, (HttpContext context) => context.GetLanguage().ToCode());
        app.MapGet(AuthLimited, () => "ok").RequireRateLimiting(RateLimitPolicies.Auth);
        app.MapGet("/test/failure/{type}", (ErrorType type) => ((Result)SampleError(type)).ToHttpResult());
        app.MapGet("/test/query", (int count) => count);
        app.MapPost(JsonBody, (SampleReading reading) => reading.CardName);
        app.MapGet("/test/ok", () => Result.Ok(new SampleReading("The Sun")).ToHttpResult());
    }

    private static Error SampleError(ErrorType type) => type switch
    {
        ErrorType.Validation => Error.Validation(
            "validation_failed",
            "One or more fields are invalid.",
            new Dictionary<string, string[]>(StringComparer.Ordinal) { ["BirthDate"] = ["The BirthDate field is required."] }),
        ErrorType.Unauthorized => Error.Unauthorized("membership.sign_in_failed", "Email or password is wrong."),
        ErrorType.Forbidden => Error.Forbidden("billing.subscription_required", "This reading needs an active subscription."),
        ErrorType.NotFound => Error.NotFound("divination.card_not_found", "The card does not exist."),
        ErrorType.Conflict => Error.Conflict("billing.event_already_processed", "The event was already processed."),
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, message: null),
    };

    internal sealed record SampleReading(string CardName);
}
