using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.ProxyV1Interaction;

/// <summary>
/// The inputs of the ListInteraction operation.
/// </summary>
public sealed record ListInteractionRequest
{
    /// <summary>
    /// The SID of the parent <see href="https://www.twilio.com/docs/proxy/api/service">Service</see> to read the resources from.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^KS[0-9a-fA-F]{32}$")]
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The SID of the parent <see href="https://www.twilio.com/docs/proxy/api/session">Session</see> to read the resources from.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^KC[0-9a-fA-F]{32}$")]
    public required string SessionSid { get; init; }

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
