namespace TwilioSdk.Requests.ConversationsV1ServiceApi;

/// <summary>
/// The inputs of the CreateService3 operation.
/// </summary>
public sealed record CreateService3Request
{
    /// <summary>
    /// The human-readable name of this service, limited to 256 characters. Optional.
    /// </summary>
    public required string FriendlyName { get; init; }
}
