namespace TwilioSdk.Requests.FlexV1InsightsSettingsCommentApi;

/// <summary>
/// The inputs of the FetchInsightsSettingsComment operation.
/// </summary>
public sealed record FetchInsightsSettingsCommentRequest
{
    /// <summary>
    /// The Authorization HTTP request header
    /// </summary>
    public string? Authorization { get; init; }
}
