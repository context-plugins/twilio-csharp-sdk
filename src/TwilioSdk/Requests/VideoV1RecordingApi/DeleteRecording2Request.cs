using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.VideoV1RecordingApi;

/// <summary>
/// The inputs of the DeleteRecording2 operation.
/// </summary>
public sealed record DeleteRecording2Request
{
    /// <summary>
    /// The SID of the Recording resource to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^RT[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
