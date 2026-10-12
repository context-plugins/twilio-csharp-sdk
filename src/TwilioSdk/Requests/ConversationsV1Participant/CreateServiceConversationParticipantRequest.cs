using System;
using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.ConversationsV1Participant;

/// <summary>
/// The inputs of the CreateServiceConversationParticipant operation.
/// </summary>
public sealed record CreateServiceConversationParticipantRequest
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
    /// The X-Twilio-Webhook-Enabled HTTP request header
    /// </summary>
    public Confirmation? XTwilioWebhookEnabled { get; init; }

    /// <summary>
    /// A unique string identifier for the conversation participant as <see href="https://www.twilio.com/docs/conversations/api/user-resource">Conversation User</see>. This parameter is non-null if (and only if) the participant is using the <see href="https://www.twilio.com/docs/conversations/sdk-overview">Conversation SDK</see> to communicate. Limited to 256 characters.
    /// </summary>
    public string? Identity { get; init; }

    /// <summary>
    /// The address of the participant's device, e.g. a phone or WhatsApp number. Together with the Proxy address, this determines a participant uniquely. This field (with <c>proxy_address</c>) is only null when the participant is interacting from an SDK endpoint (see the <c>identity</c> field).
    /// </summary>
    public string? MessagingBindingAddress { get; init; }

    /// <summary>
    /// The address of the Twilio phone number (or WhatsApp number) that the participant is in contact with. This field, together with participant address, is only null when the participant is interacting from an SDK endpoint (see the <c>identity</c> field).
    /// </summary>
    public string? MessagingBindingProxyAddress { get; init; }

    /// <summary>
    /// The date on which this resource was created.
    /// </summary>
    public DateTimeOffset? DateCreated { get; init; }

    /// <summary>
    /// The date on which this resource was last updated.
    /// </summary>
    public DateTimeOffset? DateUpdated { get; init; }

    /// <summary>
    /// An optional string metadata field you can use to store any data you wish. The string value must contain structurally valid JSON if specified.  <b>Note</b> that if the attributes are not set <c>{}</c> will be returned.
    /// </summary>
    public string? Attributes { get; init; }

    /// <summary>
    /// The address of the Twilio phone number that is used in Group MMS.
    /// </summary>
    public string? MessagingBindingProjectedAddress { get; init; }

    /// <summary>
    /// The SID of a conversation-level <see href="https://www.twilio.com/docs/conversations/api/role-resource">Role</see> to assign to the participant.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^RL[0-9a-fA-F]{32}$")]
    public string? RoleSid { get; init; }
}
