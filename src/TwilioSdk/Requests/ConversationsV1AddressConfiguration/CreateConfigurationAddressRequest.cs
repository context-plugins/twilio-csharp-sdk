using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.ConversationsV1AddressConfiguration;

/// <summary>
/// The inputs of the CreateConfigurationAddress operation.
/// </summary>
public sealed record CreateConfigurationAddressRequest
{
    /// <summary>
    /// Type of Address, value can be <c>whatsapp</c> or <c>sms</c>.
    /// </summary>
    public required ConfigurationAddressEnumType Type { get; init; }

    /// <summary>
    /// The unique address to be configured. The address can be a whatsapp address or phone number
    /// </summary>
    public required string Address { get; init; }

    /// <summary>
    /// The human-readable name of this configuration, limited to 256 characters. Optional.
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// Enable/Disable auto-creating conversations for messages to this address
    /// </summary>
    public bool? AutoCreationEnabled { get; init; }

    public ConfigurationAddressEnumAutoCreationType? AutoCreationType { get; init; }

    /// <summary>
    /// Conversation Service for the auto-created conversation. If not set, the conversation is created in the default service.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^IS[0-9a-fA-F]{32}$")]
    public string? AutoCreationConversationServiceSid { get; init; }

    /// <summary>
    /// For type <c>webhook</c>, the url for the webhook request.
    /// </summary>
    public string? AutoCreationWebhookUrl { get; init; }

    public ConfigurationAddressEnumMethod? AutoCreationWebhookMethod { get; init; }

    /// <summary>
    /// The list of events, firing webhook event for this Conversation. Values can be any of the following: <c>onMessageAdded</c>, <c>onMessageUpdated</c>, <c>onMessageRemoved</c>, <c>onConversationUpdated</c>, <c>onConversationStateUpdated</c>, <c>onConversationRemoved</c>, <c>onParticipantAdded</c>, <c>onParticipantUpdated</c>, <c>onParticipantRemoved</c>, <c>onDeliveryUpdated</c>
    /// </summary>
    public IReadOnlyList<string>? AutoCreationWebhookFilters { get; init; }

    /// <summary>
    /// For type <c>studio</c>, the studio flow SID where the webhook should be sent to.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^FW[0-9a-fA-F]{32}$")]
    public string? AutoCreationStudioFlowSid { get; init; }

    /// <summary>
    /// For type <c>studio</c>, number of times to retry the webhook request
    /// </summary>
    public int? AutoCreationStudioRetryCount { get; init; }

    /// <summary>
    /// An ISO 3166-1 alpha-2n country code which the address belongs to. This is currently only applicable to short code addresses.
    /// </summary>
    public string? AddressCountry { get; init; }
}
