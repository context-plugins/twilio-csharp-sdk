using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.InsightsV1Event;

/// <summary>
/// The inputs of the ListEvent2 operation.
/// </summary>
public sealed record ListEvent2Request
{
    /// <summary>
    /// The unique SID identifier of the Call.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CA[0-9a-fA-F]{32}$")]
    public required string CallSid { get; init; }

    /// <summary>
    /// The Edge of this Event. One of <c>unknown_edge</c>, <c>carrier_edge</c>, <c>sip_edge</c>, <c>sdk_edge</c> or <c>client_edge</c>.
    /// </summary>
    public EventEnumTwilioEdge? Edge { get; init; }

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
