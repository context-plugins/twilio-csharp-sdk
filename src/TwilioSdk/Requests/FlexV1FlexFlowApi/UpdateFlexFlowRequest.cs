using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.FlexV1FlexFlowApi;

/// <summary>
/// The inputs of the UpdateFlexFlow operation.
/// </summary>
public sealed record UpdateFlexFlowRequest
{
    /// <summary>
    /// The SID of the Flex Flow resource to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^FO[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// A descriptive string that you create to describe the Flex Flow resource.
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// The SID of the chat service.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^IS[0-9a-fA-F]{32}$")]
    public string? ChatServiceSid { get; init; }

    /// <summary>
    /// The channel type. One of <c>web</c>, <c>facebook</c>, <c>sms</c>, <c>whatsapp</c>, <c>line</c> or <c>custom</c>. By default, Studio’s Send to Flex widget passes it on to the Task attributes for Tasks created based on this Flex Flow. The Task attributes will be used by the Flex UI to render the respective Task as appropriate (applying channel-specific design and length limits). If <c>channelType</c> is <c>facebook</c>, <c>whatsapp</c> or <c>line</c>, the Send to Flex widget should set the Task Channel to Programmable Chat.
    /// </summary>
    public FlexFlowEnumChannelType? ChannelType { get; init; }

    /// <summary>
    /// The channel contact's Identity.
    /// </summary>
    public string? ContactIdentity { get; init; }

    /// <summary>
    /// Whether the new Flex Flow is enabled.
    /// </summary>
    public bool? Enabled { get; init; }

    /// <summary>
    /// The software that will handle inbound messages. <see href="https://www.twilio.com/docs/flex/developer/messaging/manage-flows#integration-types">Integration Type</see> can be: <c>studio</c>, <c>external</c>,  or <c>task</c>.
    /// </summary>
    public FlexFlowEnumIntegrationType? IntegrationType { get; init; }

    /// <summary>
    /// The SID of the Studio Flow. Required when <c>integrationType</c> is <c>studio</c>.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^FW[0-9a-fA-F]{32}$")]
    public string? IntegrationFlowSid { get; init; }

    /// <summary>
    /// The URL of the external webhook. Required when <c>integrationType</c> is <c>external</c>.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? IntegrationUrl { get; init; }

    /// <summary>
    /// The Workspace SID for a new Task. Required when <c>integrationType</c> is <c>task</c>.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WS[0-9a-fA-F]{32}$")]
    public string? IntegrationWorkspaceSid { get; init; }

    /// <summary>
    /// The Workflow SID for a new Task. Required when <c>integrationType</c> is <c>task</c>.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^WW[0-9a-fA-F]{32}$")]
    public string? IntegrationWorkflowSid { get; init; }

    /// <summary>
    /// The Task Channel SID (TCXXXX) or unique name (e.g., <c>sms</c>) to use for the Task that will be created. Applicable and required when <c>integrationType</c> is <c>task</c>. The default value is <c>default</c>.
    /// </summary>
    public string? IntegrationChannel { get; init; }

    /// <summary>
    /// The Task timeout in seconds for a new Task. Default is 86,400 seconds (24 hours). Optional when <c>integrationType</c> is <c>task</c>, not applicable otherwise.
    /// </summary>
    public int? IntegrationTimeout { get; init; }

    /// <summary>
    /// The Task priority of a new Task. The default priority is 0. Optional when <c>integrationType</c> is <c>task</c>, not applicable otherwise.
    /// </summary>
    public int? IntegrationPriority { get; init; }

    /// <summary>
    /// In the context of outbound messaging, defines whether to create a Task immediately (and therefore reserve the conversation to current agent), or delay Task creation until the customer sends the first response. Set to false to create immediately, true to delay Task creation. This setting is only applicable for outbound messaging.
    /// </summary>
    public bool? IntegrationCreationOnMessage { get; init; }

    /// <summary>
    /// When enabled, Flex will keep the chat channel active so that it may be used for subsequent interactions with a contact identity. Defaults to <c>false</c>.
    /// </summary>
    public bool? LongLived { get; init; }

    /// <summary>
    /// When enabled, the Messaging Channel Janitor will remove active Proxy sessions if the associated Task is deleted outside of the Flex UI. Defaults to <c>false</c>.
    /// </summary>
    public bool? JanitorEnabled { get; init; }

    /// <summary>
    /// The number of times to retry the Studio Flow or webhook in case of failure. Takes integer values from 0 to 3 with the default being 3. Optional when <c>integrationType</c> is <c>studio</c> or <c>external</c>, not applicable otherwise.
    /// </summary>
    public int? IntegrationRetryCount { get; init; }
}
