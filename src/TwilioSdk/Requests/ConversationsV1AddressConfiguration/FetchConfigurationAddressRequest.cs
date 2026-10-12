namespace TwilioSdk.Requests.ConversationsV1AddressConfiguration;

/// <summary>
/// The inputs of the FetchConfigurationAddress operation.
/// </summary>
public sealed record FetchConfigurationAddressRequest
{
    /// <summary>
    /// The SID of the Address Configuration resource. This value can be either the <c>sid</c> or the <c>address</c> of the configuration
    /// </summary>
    public required string Sid { get; init; }
}
