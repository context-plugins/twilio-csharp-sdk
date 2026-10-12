using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.InsightsV1ConferenceApi;

/// <summary>
/// The inputs of the FetchConference2 operation.
/// </summary>
public sealed record FetchConference2Request
{
    /// <summary>
    /// The unique SID identifier of the Conference.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CF[0-9a-fA-F]{32}$")]
    public required string ConferenceSid { get; init; }
}
