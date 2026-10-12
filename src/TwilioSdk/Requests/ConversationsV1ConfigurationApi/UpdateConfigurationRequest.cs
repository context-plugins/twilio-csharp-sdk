using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.ConversationsV1ConfigurationApi;

/// <summary>
/// The inputs of the UpdateConfiguration operation.
/// </summary>
public sealed record UpdateConfigurationRequest
{
    /// <summary>
    /// The SID of the default <see href="https://www.twilio.com/docs/conversations/api/service-resource">Conversation Service</see> to use when creating a conversation.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^IS[0-9a-fA-F]{32}$")]
    public string? DefaultChatServiceSid { get; init; }

    /// <summary>
    /// The SID of the default <see href="https://www.twilio.com/docs/messaging/api/service-resource">Messaging Service</see> to use when creating a conversation.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^MG[0-9a-fA-F]{32}$")]
    public string? DefaultMessagingServiceSid { get; init; }

    /// <summary>
    /// Default ISO8601 duration when conversation will be switched to <c>inactive</c> state. Minimum value for this timer is 1 minute.
    /// </summary>
    public string? DefaultInactiveTimer { get; init; }

    /// <summary>
    /// Default ISO8601 duration when conversation will be switched to <c>closed</c> state. Minimum value for this timer is 10 minutes.
    /// </summary>
    public string? DefaultClosedTimer { get; init; }
}
