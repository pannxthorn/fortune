namespace Fortune.Api.Errors;

/// <summary>
/// Makes every error response ProblemDetails: failed results, unknown routes, rate limits and unhandled exceptions.
/// </summary>
public static class ProblemDetailsSetup
{
    public static IServiceCollection AddProblemDetailsForAllErrors(this IServiceCollection services)
    {
        // A request that cannot be bound (broken JSON, a value of the wrong type) is a 400 in every environment.
        // Development would otherwise throw, and the exception handler would turn it into a 500.
        services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = false);

        return services.AddProblemDetails(options => options.CustomizeProblemDetails = context =>
        {
            var problem = context.ProblemDetails;
            problem.Extensions.TryAdd(ErrorHttpMapping.CodeExtension, DefaultCodeOf(problem.Status));
        });
    }

    public static IApplicationBuilder UseProblemDetailsForAllErrors(this IApplicationBuilder app)
    {
        // Unhandled exceptions become a 500 without the exception message or stack trace; they are logged instead.
        app.UseExceptionHandler();

        // Responses that leave the pipeline with an error status and no body, such as an unknown route.
        app.UseStatusCodePages();

        return app;
    }

    // Errors that do not come from a Result still get a code, so clients can always switch on "code".
    private static string DefaultCodeOf(int? status) => status switch
    {
        StatusCodes.Status400BadRequest => "bad_request",
        StatusCodes.Status401Unauthorized => "unauthorized",
        StatusCodes.Status403Forbidden => "forbidden",
        StatusCodes.Status404NotFound => "not_found",
        StatusCodes.Status405MethodNotAllowed => "method_not_allowed",
        StatusCodes.Status429TooManyRequests => "too_many_requests",
        StatusCodes.Status500InternalServerError => "internal_error",
        _ => $"http_{status}",
    };
}
