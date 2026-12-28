using System.ComponentModel.DataAnnotations;

namespace Fortune.Api.RateLimiting;

/// <summary>
/// Requests allowed per client IP address in each one-minute window. Read from the "RateLimiting" section.
/// </summary>
public sealed record RateLimitSettings
{
    public const string SectionName = "RateLimiting";

    /// <summary>Applies to every endpoint except /health.</summary>
    [Range(1, int.MaxValue)]
    public int PermitsPerMinute { get; init; } = 60;

    /// <summary>Applies on top of the global limit to endpoints that use <see cref="RateLimitPolicies.Auth"/>.</summary>
    [Range(1, int.MaxValue)]
    public int AuthPermitsPerMinute { get; init; } = 10;
}
