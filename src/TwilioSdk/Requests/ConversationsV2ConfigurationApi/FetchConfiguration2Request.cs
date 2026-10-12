namespace TwilioSdk.Requests.ConversationsV2ConfigurationApi;

/// <summary>
/// The inputs of the FetchConfiguration2 operation.
/// </summary>
public sealed record FetchConfiguration2Request
{
    public required string Sid { get; init; }
}
