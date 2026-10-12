using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.NumbersV1SigningRequestConfigurationApi;

/// <summary>
/// The inputs of the ListSigningRequestConfiguration operation.
/// </summary>
public sealed record ListSigningRequestConfigurationRequest
{
    /// <summary>
    /// The country ISO code to apply this configuration, this is an optional field, Example: US, MX
    /// </summary>
    public string? Country { get; init; }

    /// <summary>
    /// The product or service for which is requesting the signature, this is an optional field, Example: Porting, Hosting
    /// </summary>
    public string? Product { get; init; }

    /// <summary>
    /// How many resources to return in each list page. The default is 50, and the maximum is 1000.
    /// </summary>
    [Minimum(1)]
    [Maximum(1000)]
    public long? PageSize { get; init; }

    /// <summary>
    /// The page index. This value is simply for client state.
    /// </summary>
    [Minimum(0)]
    public int? Page { get; init; }

    /// <summary>
    /// The page token. This is provided by the API.
    /// </summary>
    public string? PageToken { get; init; }
}
