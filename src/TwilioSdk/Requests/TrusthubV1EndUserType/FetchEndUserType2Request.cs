namespace TwilioSdk.Requests.TrusthubV1EndUserType;

/// <summary>
/// The inputs of the FetchEndUserType2 operation.
/// </summary>
public sealed record FetchEndUserType2Request
{
    /// <summary>
    /// The unique string that identifies the End-User Type resource.
    /// </summary>
    public required string Sid { get; init; }
}
