using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.VideoV1RecordingApi;

/// <summary>
/// The inputs of the FetchRecording2 operation.
/// </summary>
public sealed record FetchRecording2Request
{
    /// <summary>
    /// The SID of the Recording resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^RT[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
