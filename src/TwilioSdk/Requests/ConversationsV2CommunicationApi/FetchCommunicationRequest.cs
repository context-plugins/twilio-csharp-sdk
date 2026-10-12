namespace TwilioSdk.Requests.ConversationsV2CommunicationApi;

/// <summary>
/// The inputs of the FetchCommunication operation.
/// </summary>
public sealed record FetchCommunicationRequest
{
    public required string ConversationSid { get; init; }

    public required string Sid { get; init; }
}
