namespace TwilioSdk.Requests.FlexV1InsightsSessionApi;

/// <summary>
/// The inputs of the CreateInsightsSession operation.
/// </summary>
public sealed record CreateInsightsSessionRequest
{
    /// <summary>
    /// The Authorization HTTP request header
    /// </summary>
    public string? Authorization { get; init; }
}
