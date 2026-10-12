namespace TwilioSdk.Requests.NumbersV2EndUserType;

/// <summary>
/// The inputs of the FetchEndUserType operation.
/// </summary>
public sealed record FetchEndUserTypeRequest
{
    /// <summary>
    /// The unique string that identifies the End-User Type resource.
    /// </summary>
    public required string Sid { get; init; }
}
