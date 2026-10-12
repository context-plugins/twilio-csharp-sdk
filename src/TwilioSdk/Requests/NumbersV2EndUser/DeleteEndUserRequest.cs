using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.NumbersV2EndUser;

/// <summary>
/// The inputs of the DeleteEndUser operation.
/// </summary>
public sealed record DeleteEndUserRequest
{
    /// <summary>
    /// The unique string created by Twilio to identify the End User resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^IT[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
