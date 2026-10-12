using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.MessagingV1ServiceApi;

/// <summary>
/// The inputs of the UpdateService operation.
/// </summary>
public sealed record UpdateServiceRequest
{
    /// <summary>
    /// The SID of the Service resource to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^MG[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// A descriptive string that you create to describe the resource. It can be up to 64 characters long.
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// The URL we call using <c>inbound_method</c> when a message is received by any phone number or short code in the Service. When this property is <c>null</c>, receiving inbound messages is disabled. All messages sent to the Twilio phone number or short code will not be logged and received on the Account. If the <c>use_inbound_webhook_on_number</c> field is enabled then the webhook url defined on the phone number will override the <c>inbound_request_url</c> defined for the Messaging Service.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? InboundRequestUrl { get; init; }

    /// <summary>
    /// The HTTP method we should use to call <c>inbound_request_url</c>. Can be <c>GET</c> or <c>POST</c> and the default is <c>POST</c>.
    /// </summary>
    public AmdStatusCallbackMethod? InboundMethod { get; init; }

    /// <summary>
    /// The URL that we call using <c>fallback_method</c> if an error occurs while retrieving or executing the TwiML from the Inbound Request URL. If the <c>use_inbound_webhook_on_number</c> field is enabled then the webhook url defined on the phone number will override the <c>fallback_url</c> defined for the Messaging Service.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? FallbackUrl { get; init; }

    /// <summary>
    /// The HTTP method we should use to call <c>fallback_url</c>. Can be: <c>GET</c> or <c>POST</c>.
    /// </summary>
    public AmdStatusCallbackMethod? FallbackMethod { get; init; }

    /// <summary>
    /// The URL we should call to <see href="https://www.twilio.com/docs/sms/api/message-resource#message-status-values">pass status updates</see> about message delivery.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? StatusCallback { get; init; }

    /// <summary>
    /// Whether to enable <see href="https://www.twilio.com/docs/messaging/services#sticky-sender">Sticky Sender</see> on the Service instance.
    /// </summary>
    public bool? StickySender { get; init; }

    /// <summary>
    /// Whether to enable the <see href="https://www.twilio.com/docs/messaging/services#mms-converter">MMS Converter</see> for messages sent through the Service instance.
    /// </summary>
    public bool? MmsConverter { get; init; }

    /// <summary>
    /// Whether to enable <see href="https://www.twilio.com/docs/messaging/services#smart-encoding">Smart Encoding</see> for messages sent through the Service instance.
    /// </summary>
    public bool? SmartEncoding { get; init; }

    /// <summary>
    /// Reserved.
    /// </summary>
    public ServiceEnumScanMessageContent? ScanMessageContent { get; init; }

    /// <summary>
    /// [OBSOLETE] Former feature used to fallback to long code sender after certain short code message failures.
    /// </summary>
    public bool? FallbackToLongCode { get; init; }

    /// <summary>
    /// Whether to enable <see href="https://www.twilio.com/docs/messaging/services#area-code-geomatch">Area Code Geomatch</see> on the Service Instance.
    /// </summary>
    public bool? AreaCodeGeomatch { get; init; }

    /// <summary>
    /// How long, in seconds, messages sent from the Service are valid. Can be an integer from <c>1</c> to <c>36,000</c>. Default value is <c>36,000</c>.
    /// </summary>
    public int? ValidityPeriod { get; init; }

    /// <summary>
    /// Reserved.
    /// </summary>
    public bool? SynchronousValidation { get; init; }

    /// <summary>
    /// A string that describes the scenario in which the Messaging Service will be used. Possible values are <c>notifications</c>, <c>marketing</c>, <c>verification</c>, <c>discussion</c>, <c>poll</c>, <c>undeclared</c>.
    /// </summary>
    public string? Usecase { get; init; }

    /// <summary>
    /// A boolean value that indicates either the webhook url configured on the phone number will be used or <c>inbound_request_url</c>/<c>fallback_url</c> url will be called when a message is received from the phone number. If this field is enabled then the webhook url defined on the phone number will override the <c>inbound_request_url</c>/<c>fallback_url</c> defined for the Messaging Service.
    /// </summary>
    public bool? UseInboundWebhookOnNumber { get; init; }
}
