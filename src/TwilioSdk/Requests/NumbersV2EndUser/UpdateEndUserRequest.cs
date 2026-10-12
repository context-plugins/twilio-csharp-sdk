using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.NumbersV2EndUser;

/// <summary>
/// The inputs of the UpdateEndUser operation.
/// </summary>
public sealed record UpdateEndUserRequest
{
    /// <summary>
    /// The unique string created by Twilio to identify the End User resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^IT[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// The string that you assigned to describe the resource.
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// The set of parameters that are the attributes of the End User resource which are derived End User Types.
    /// </summary>
    public object? Attributes { get; init; }
}
