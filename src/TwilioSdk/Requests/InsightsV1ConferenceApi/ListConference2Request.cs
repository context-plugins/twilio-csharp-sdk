using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation.Attributes;

namespace TwilioSdk.Requests.InsightsV1ConferenceApi;

/// <summary>
/// The inputs of the ListConference2 operation.
/// </summary>
public sealed record ListConference2Request
{
    /// <summary>
    /// The SID of the conference.
    /// </summary>
    public string? ConferenceSid { get; init; }

    /// <summary>
    /// Custom label for the conference resource, up to 64 characters.
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// Conference status.
    /// </summary>
    public string? Status { get; init; }

    /// <summary>
    /// Conferences created after the provided timestamp specified in ISO 8601 format
    /// </summary>
    public string? CreatedAfter { get; init; }

    /// <summary>
    /// Conferences created before the provided timestamp specified in ISO 8601 format.
    /// </summary>
    public string? CreatedBefore { get; init; }

    /// <summary>
    /// Twilio region where the conference media was mixed.
    /// </summary>
    public string? MixerRegion { get; init; }

    /// <summary>
    /// Tags applied by Twilio for common potential configuration, quality, or performance issues.
    /// </summary>
    public string? Tags { get; init; }

    /// <summary>
    /// Account SID for the subaccount whose resources you wish to retrieve.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public string? Subaccount { get; init; }

    /// <summary>
    /// Potential configuration, behavior, or performance issues detected during the conference.
    /// </summary>
    public string? DetectedIssues { get; init; }

    /// <summary>
    /// Conference end reason; e.g. last participant left, modified by API, etc.
    /// </summary>
    public string? EndReason { get; init; }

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
