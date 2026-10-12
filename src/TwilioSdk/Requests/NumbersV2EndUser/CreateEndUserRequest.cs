using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.NumbersV2EndUser;

/// <summary>
/// The inputs of the CreateEndUser operation.
/// </summary>
public sealed record CreateEndUserRequest
{
    /// <summary>
    /// The string that you assigned to describe the resource.
    /// </summary>
    public required string FriendlyName { get; init; }

    /// <summary>
    /// The type of end user of the Bundle resource - can be <c>individual</c> or <c>business</c>.
    /// </summary>
    public required EndUserEnumType Type { get; init; }

    /// <summary>
    /// The set of parameters that are the attributes of the End User resource which are derived End User Types.
    /// </summary>
    public object? Attributes { get; init; }
}
