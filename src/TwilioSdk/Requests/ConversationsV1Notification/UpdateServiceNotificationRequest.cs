using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.ConversationsV1Notification;

/// <summary>
/// The inputs of the UpdateServiceNotification operation.
/// </summary>
public sealed record UpdateServiceNotificationRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/conversations/api/service-resource">Conversation Service</see> the Configuration applies to.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^IS[0-9a-fA-F]{32}$")]
    public required string ChatServiceSid { get; init; }

    /// <summary>
    /// Weather the notification logging is enabled.
    /// </summary>
    public bool? LogEnabled { get; init; }

    /// <summary>
    /// Whether to send a notification when a new message is added to a conversation. The default is <c>false</c>.
    /// </summary>
    public bool? NewMessageEnabled { get; init; }

    /// <summary>
    /// The template to use to create the notification text displayed when a new message is added to a conversation and <c>new_message.enabled</c> is <c>true</c>.
    /// </summary>
    public string? NewMessageTemplate { get; init; }

    /// <summary>
    /// The name of the sound to play when a new message is added to a conversation and <c>new_message.enabled</c> is <c>true</c>.
    /// </summary>
    public string? NewMessageSound { get; init; }

    /// <summary>
    /// Whether the new message badge is enabled. The default is <c>false</c>.
    /// </summary>
    public bool? NewMessageBadgeCountEnabled { get; init; }

    /// <summary>
    /// Whether to send a notification when a participant is added to a conversation. The default is <c>false</c>.
    /// </summary>
    public bool? AddedToConversationEnabled { get; init; }

    /// <summary>
    /// The template to use to create the notification text displayed when a participant is added to a conversation and <c>added_to_conversation.enabled</c> is <c>true</c>.
    /// </summary>
    public string? AddedToConversationTemplate { get; init; }

    /// <summary>
    /// The name of the sound to play when a participant is added to a conversation and <c>added_to_conversation.enabled</c> is <c>true</c>.
    /// </summary>
    public string? AddedToConversationSound { get; init; }

    /// <summary>
    /// Whether to send a notification to a user when they are removed from a conversation. The default is <c>false</c>.
    /// </summary>
    public bool? RemovedFromConversationEnabled { get; init; }

    /// <summary>
    /// The template to use to create the notification text displayed to a user when they are removed from a conversation and <c>removed_from_conversation.enabled</c> is <c>true</c>.
    /// </summary>
    public string? RemovedFromConversationTemplate { get; init; }

    /// <summary>
    /// The name of the sound to play to a user when they are removed from a conversation and <c>removed_from_conversation.enabled</c> is <c>true</c>.
    /// </summary>
    public string? RemovedFromConversationSound { get; init; }

    /// <summary>
    /// Whether to send a notification when a new message with media/file attachments is added to a conversation. The default is <c>false</c>.
    /// </summary>
    public bool? NewMessageWithMediaEnabled { get; init; }

    /// <summary>
    /// The template to use to create the notification text displayed when a new message with media/file attachments is added to a conversation and <c>new_message.attachments.enabled</c> is <c>true</c>.
    /// </summary>
    public string? NewMessageWithMediaTemplate { get; init; }
}
