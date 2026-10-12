namespace TwilioSdk.Requests.TrusthubV1EndUserApi;

/// <summary>
/// The inputs of the CreateEndUser2 operation.
/// </summary>
public sealed record CreateEndUser2Request
{
    /// <summary>
    /// The string that you assigned to describe the resource.
    /// </summary>
    public required string FriendlyName { get; init; }

    /// <summary>
    /// The type of end user of the Bundle resource - can be <c>individual</c> or <c>business</c>.
    /// </summary>
    public required string Type { get; init; }

    /// <summary>
    /// The set of parameters that are the attributes of the End User resource which are derived End User Types.
    /// </summary>
    public object? Attributes { get; init; }
}
