namespace TwilioSdk.Requests.FlexV2WebChannels;

/// <summary>
/// The inputs of the CreateWebChannel2 operation.
/// </summary>
public sealed record CreateWebChannel2Request
{
    /// <summary>
    /// The Ui-Version HTTP request header
    /// </summary>
    public string? UiVersion { get; init; }

    /// <summary>
    /// The SID of the Conversations Address. See <see href="https://www.twilio.com/docs/conversations/api/address-configuration-resource">Address Configuration Resource</see> for configuration details. When a conversation is created on the Flex backend, the callback URL will be set to the corresponding Studio Flow SID or webhook URL in your address configuration.
    /// </summary>
    public required string AddressSid { get; init; }

    /// <summary>
    /// The Conversation's friendly name. See the <see href="https://www.twilio.com/docs/conversations/api/conversation-resource">Conversation resource</see> for an example.
    /// </summary>
    public string? ChatFriendlyName { get; init; }

    /// <summary>
    /// The Conversation participant's friendly name. See the <see href="https://www.twilio.com/docs/conversations/api/conversation-participant-resource">Conversation Participant Resource</see> for an example.
    /// </summary>
    public string? CustomerFriendlyName { get; init; }

    /// <summary>
    /// The pre-engagement data.
    /// </summary>
    public string? PreEngagementData { get; init; }

    /// <summary>
    /// The Identity of the guest user. See the <see href="https://www.twilio.com/docs/conversations/api/user-resource">Conversation User Resource</see> for an example.
    /// </summary>
    public string? Identity { get; init; }
}
