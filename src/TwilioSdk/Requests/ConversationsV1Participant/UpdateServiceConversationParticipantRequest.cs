using System;
using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.ConversationsV1Participant;

/// <summary>
/// The inputs of the UpdateServiceConversationParticipant operation.
/// </summary>
public sealed record UpdateServiceConversationParticipantRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/conversations/api/service-resource">Conversation Service</see> the Participant resource is associated with.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^IS[0-9a-fA-F]{32}$")]
    public required string ChatServiceSid { get; init; }

    /// <summary>
    /// The unique ID of the <see href="https://www.twilio.com/docs/conversations/api/conversation-resource">Conversation</see> for this participant.
    /// </summary>
    public required string ConversationSid { get; init; }

    /// <summary>
    /// A 34 character string that uniquely identifies this resource.
    /// </summary>
    public required string Sid { get; init; }

    /// <summary>
    /// The X-Twilio-Webhook-Enabled HTTP request header
    /// </summary>
    public Confirmation? XTwilioWebhookEnabled { get; init; }

    /// <summary>
    /// The date on which this resource was created.
    /// </summary>
    public DateTimeOffset? DateCreated { get; init; }

    /// <summary>
    /// The date on which this resource was last updated.
    /// </summary>
    public DateTimeOffset? DateUpdated { get; init; }

    /// <summary>
    /// A unique string identifier for the conversation participant as <see href="https://www.twilio.com/docs/conversations/api/user-resource">Conversation User</see>. This parameter is non-null if (and only if) the participant is using the <see href="https://www.twilio.com/docs/conversations/sdk-overview">Conversation SDK</see> to communicate. Limited to 256 characters.
    /// </summary>
    public string? Identity { get; init; }

    /// <summary>
    /// An optional string metadata field you can use to store any data you wish. The string value must contain structurally valid JSON if specified.  <b>Note</b> that if the attributes are not set <c>{}</c> will be returned.
    /// </summary>
    public string? Attributes { get; init; }

    /// <summary>
    /// The SID of a conversation-level <see href="https://www.twilio.com/docs/conversations/api/role-resource">Role</see> to assign to the participant.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^RL[0-9a-fA-F]{32}$")]
    public string? RoleSid { get; init; }

    /// <summary>
    /// The address of the Twilio phone number that the participant is in contact with. 'null' value will remove it.
    /// </summary>
    public string? MessagingBindingProxyAddress { get; init; }

    /// <summary>
    /// The address of the Twilio phone number that is used in Group MMS. 'null' value will remove it.
    /// </summary>
    public string? MessagingBindingProjectedAddress { get; init; }

    /// <summary>
    /// Index of last “read” message in the <see href="https://www.twilio.com/docs/conversations/api/conversation-resource">Conversation</see> for the Participant.
    /// </summary>
    public int? LastReadMessageIndex { get; init; }

    /// <summary>
    /// Timestamp of last “read” message in the <see href="https://www.twilio.com/docs/conversations/api/conversation-resource">Conversation</see> for the Participant.
    /// </summary>
    public string? LastReadTimestamp { get; init; }
}
