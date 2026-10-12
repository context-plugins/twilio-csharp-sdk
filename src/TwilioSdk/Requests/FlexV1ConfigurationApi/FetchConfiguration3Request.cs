namespace TwilioSdk.Requests.FlexV1ConfigurationApi;

/// <summary>
/// The inputs of the FetchConfiguration3 operation.
/// </summary>
public sealed record FetchConfiguration3Request
{
    /// <summary>
    /// The Pinned UI version of the Configuration resource to fetch.
    /// </summary>
    public string? UiVersion { get; init; }
}
