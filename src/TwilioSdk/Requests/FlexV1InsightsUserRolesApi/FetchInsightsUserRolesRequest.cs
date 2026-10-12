namespace TwilioSdk.Requests.FlexV1InsightsUserRolesApi;

/// <summary>
/// The inputs of the FetchInsightsUserRoles operation.
/// </summary>
public sealed record FetchInsightsUserRolesRequest
{
    /// <summary>
    /// The Authorization HTTP request header
    /// </summary>
    public string? Authorization { get; init; }
}
