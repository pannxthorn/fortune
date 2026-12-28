namespace Fortune.Api.RateLimiting;

public static class RateLimitPolicies
{
    /// <summary>The stricter limit for sign-up, sign-in and token refresh endpoints.</summary>
    public const string Auth = "auth";
}
