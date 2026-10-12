using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.Api20100401Message;

/// <summary>
/// The inputs of the CreateMessage operation.
/// </summary>
public sealed record CreateMessageRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> creating the Message resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The recipient's phone number in <see href="https://www.twilio.com/docs/glossary/what-e164">E.164</see> format (for SMS/MMS) or <see href="https://www.twilio.com/docs/messaging/channels">channel address</see>, e.g. <c>whatsapp:+15552229999</c>.
    /// </summary>
    public required string To { get; init; }

    /// <summary>
    /// The URL of the endpoint to which Twilio sends <see href="https://www.twilio.com/docs/sms/api/message-resource#twilios-request-to-the-statuscallback-url">Message status callback requests</see>. URL must contain a valid hostname and underscores are not allowed. If you include this parameter with the <c>messaging_service_sid</c>, Twilio uses this URL instead of the Status Callback URL of the <see href="https://www.twilio.com/docs/messaging/api/service-resource">Messaging Service</see>.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? StatusCallback { get; init; }

    /// <summary>
    /// The SID of the associated <see href="https://www.twilio.com/docs/usage/api/applications">TwiML Application</see>. <see href="https://www.twilio.com/docs/sms/api/message-resource#twilios-request-to-the-statuscallback-url">Message status callback requests</see> are sent to the TwiML App's <c>message_status_callback</c> URL. Note that the <c>status_callback</c> parameter of a request takes priority over the <c>application_sid</c> parameter; if both are included <c>application_sid</c> is ignored.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AP[0-9a-fA-F]{32}$")]
    public string? ApplicationSid { get; init; }

    /// <summary>
    /// [OBSOLETE] This parameter will no longer have any effect as of 2024-06-03.
    /// </summary>
    public double? MaxPrice { get; init; }

    /// <summary>
    /// Boolean indicating whether or not you intend to provide delivery confirmation feedback to Twilio (used in conjunction with the <see href="https://www.twilio.com/docs/sms/api/message-feedback-resource">Message Feedback subresource</see>). Default value is <c>false</c>.
    /// </summary>
    public bool? ProvideFeedback { get; init; }

    /// <summary>
    /// Total number of attempts made (including this request) to send the message regardless of the provider used
    /// </summary>
    public int? Attempt { get; init; }

    /// <summary>
    /// The maximum length in seconds that the Message can remain in Twilio's outgoing message queue. If a queued Message exceeds the <c>validity_period</c>, the Message is not sent. Accepted values are integers from <c>1</c> to <c>36000</c>. Default value is <c>36000</c>. A <c>validity_period</c> greater than <c>5</c> is recommended. <see href="https://www.twilio.com/blog/take-more-control-of-outbound-messages-using-validity-period-html">Learn more about the validity period</see>
    /// </summary>
    public int? ValidityPeriod { get; init; }

    /// <summary>
    /// Reserved
    /// </summary>
    public bool? ForceDelivery { get; init; }

    /// <summary>
    /// Determines if the message content can be stored or redacted based on privacy settings
    /// </summary>
    public MessageEnumContentRetention? ContentRetention { get; init; }

    /// <summary>
    /// Determines if the address can be stored or obfuscated based on privacy settings
    /// </summary>
    public MessageEnumAddressRetention? AddressRetention { get; init; }

    /// <summary>
    /// Whether to detect Unicode characters that have a similar GSM-7 character and replace them. Can be: <c>true</c> or <c>false</c>.
    /// </summary>
    public bool? SmartEncoded { get; init; }

    /// <summary>
    /// Rich actions for non-SMS/MMS channels. Used for <see href="https://www.twilio.com/docs/whatsapp/message-features#location-messages-with-whatsapp">sending location in WhatsApp messages</see>.
    /// </summary>
    public IReadOnlyList<string>? PersistentAction { get; init; }

    public MessageEnumTrafficType? TrafficType { get; init; }

    /// <summary>
    /// For Messaging Services with <see href="https://www.twilio.com/docs/messaging/features/link-shortening">Link Shortening configured</see> only: A Boolean indicating whether or not Twilio should shorten links in the <c>body</c> of the Message. Default value is <c>false</c>. If <c>true</c>, the <c>messaging_service_sid</c> parameter must also be provided.
    /// </summary>
    public bool? ShortenUrls { get; init; }

    /// <summary>
    /// For Messaging Services only: Include this parameter with a value of <c>fixed</c> in conjuction with the <c>send_time</c> parameter in order to <see href="https://www.twilio.com/docs/messaging/features/message-scheduling">schedule a Message</see>.
    /// </summary>
    public MessageEnumScheduleType? ScheduleType { get; init; }

    /// <summary>
    /// The time that Twilio will send the message. Must be in ISO 8601 format.
    /// </summary>
    public DateTimeOffset? SendAt { get; init; }

    /// <summary>
    /// If set to <c>true</c>, Twilio delivers the message as a single MMS message, regardless of the presence of media.
    /// </summary>
    public bool? SendAsMms { get; init; }

    /// <summary>
    /// For <see href="https://www.twilio.com/docs/content">Content Editor/API</see> only: Key-value pairs of <see href="https://www.twilio.com/docs/content/using-variables-with-content-api">Template variables</see> and their substitution values. <c>content_sid</c> parameter must also be provided. If values are not defined in the <c>content_variables</c> parameter, the <see href="https://www.twilio.com/docs/content/content-api-resources#create-templates">Template's default placeholder values</see> are used.
    /// </summary>
    public string? ContentVariables { get; init; }

    /// <summary>
    /// Include this parameter with a value of <c>disable</c> to skip any kind of risk check on the respective message request.
    /// </summary>
    public MessageEnumRiskCheck? RiskCheck { get; init; }

    /// <summary>
    /// The sender's Twilio phone number (in <see href="https://en.wikipedia.org/wiki/E.164">E.164</see> format), <see href="https://www.twilio.com/docs/sms/quickstart">alphanumeric sender ID</see>, <see href="https://www.twilio.com/docs/iot/wireless/programmable-wireless-send-machine-machine-sms-commands">Wireless SIM</see>, <see href="https://www.twilio.com/en-us/messaging/channels/sms/short-codes">short code</see>, or <see href="https://www.twilio.com/docs/messaging/channels">channel address</see> (e.g., <c>whatsapp:+15554449999</c>). The value of the <c>from</c> parameter must be a sender that is hosted within Twilio and belongs to the Account creating the Message. If you are using <c>messaging_service_sid</c>, this parameter can be empty (Twilio assigns a <c>from</c> value from the Messaging Service's Sender Pool) or you can provide a specific sender from your Sender Pool.
    /// </summary>
    public string? From { get; init; }

    /// <summary>
    /// A fallback SMS sender to use when the recipient cannot be reached over RCS. This parameter may only be used when also providing a <see href="https://twilio.com/docs/messaging/services">Messaging Service</see> containing an RCS sender. The fallback SMS sender must be either a Twilio phone number (in <see href="https://en.wikipedia.org/wiki/E.164">E.164</see> format), <see href="https://www.twilio.com/docs/sms/quickstart">alphanumeric sender ID</see>, or <see href="https://www.twilio.com/en-us/messaging/channels/sms/short-codes">short code</see>, hosted within Twilio and belong to the Account creating the Message.
    /// </summary>
    public string? FallbackFrom { get; init; }

    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/messaging/services">Messaging Service</see> you want to associate with the Message. When this parameter is provided and the <c>from</c> parameter is omitted, Twilio selects the optimal sender from the Messaging Service's Sender Pool. You may also provide a <c>from</c> parameter if you want to use a specific Sender from the Sender Pool.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^MG[0-9a-fA-F]{32}$")]
    public string? MessagingServiceSid { get; init; }

    /// <summary>
    /// The text content of the outgoing message. Can be up to 1,600 characters in length. SMS only: If the <c>body</c> contains more than 160 <see href="https://www.twilio.com/docs/glossary/what-is-gsm-7-character-encoding">GSM-7</see> characters (or 70 <see href="https://www.twilio.com/docs/glossary/what-is-ucs-2-character-encoding">UCS-2</see> characters), the message is segmented and charged accordingly. For long <c>body</c> text, consider using the <see href="https://www.twilio.com/blog/mms-for-long-text-messages">send_as_mms parameter</see>.
    /// </summary>
    public string? Body { get; init; }

    /// <summary>
    /// The URL of media to include in the Message content. <c>jpeg</c>, <c>jpg</c>, <c>gif</c>, and <c>png</c> file types are fully supported by Twilio and content is formatted for delivery on destination devices. The media size limit is 5 MB for supported file types (<c>jpeg</c>, <c>jpg</c>, <c>png</c>, <c>gif</c>) and 500 KB for <see href="https://www.twilio.com/docs/messaging/guides/accepted-mime-types">other types</see> of accepted media. To send more than one image in the message, provide multiple <c>media_url</c> parameters in the POST request. You can include up to ten <c>media_url</c> parameters per message. <see href="https://support.twilio.com/hc/en-us/articles/223179808-Sending-and-receiving-MMS-messages">International</see> and <see href="https://support.twilio.com/hc/en-us/articles/223133707-Is-MMS-supported-for-all-carriers-in-US-and-Canada-">carrier</see> limits apply.
    /// </summary>
    public IReadOnlyList<string>? MediaUrl { get; init; }

    /// <summary>
    /// For <see href="https://www.twilio.com/docs/content">Content Editor/API</see> only: The SID of the Content Template to be used with the Message, e.g., <c>HXXXXXXXXXXXXXXXXXXXXXXXXXXXXX</c>. If this parameter is not provided, a Content Template is not used. Find the SID in the Console on the Content Editor page. For Content API users, the SID is found in Twilio's response when <see href="https://www.twilio.com/docs/content/content-api-resources#create-templates">creating the Template</see> or by <see href="https://www.twilio.com/docs/content/content-api-resources#fetch-all-content-resources">fetching your Templates</see>.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^HX[0-9a-fA-F]{32}$")]
    public string? ContentSid { get; init; }
}
