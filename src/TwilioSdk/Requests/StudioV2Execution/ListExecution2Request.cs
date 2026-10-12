using System;
using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.StudioV2Execution;

/// <summary>
/// The inputs of the ListExecution2 operation.
/// </summary>
public sealed record ListExecution2Request
{
    /// <summary>
    /// The SID of the Flow with the Execution resources to read.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^FW[0-9a-fA-F]{32}$")]
    public required string FlowSid { get; init; }

    /// <summary>
    /// Only show Execution resources with the given status. Can be: <c>active</c> or <c>ended</c>.
    /// </summary>
    public EngagementEnumStatus? Status { get; init; }

    /// <summary>
    /// Only show Execution resources starting on or after this <see href="https://en.wikipedia.org/wiki/ISO_8601">ISO 8601</see> date-time, given as <c>YYYY-MM-DDThh:mm:ss-hh:mm</c>.
    /// </summary>
    public DateTimeOffset? DateCreatedFrom { get; init; }

    /// <summary>
    /// Only show Execution resources starting before this <see href="https://en.wikipedia.org/wiki/ISO_8601">ISO 8601</see> date-time, given as <c>YYYY-MM-DDThh:mm:ss-hh:mm</c>.
    /// </summary>
    public DateTimeOffset? DateCreatedTo { get; init; }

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
