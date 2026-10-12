using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.Api20100401Domain;

/// <summary>
/// The inputs of the UpdateSipDomain operation.
/// </summary>
public sealed record UpdateSipDomainRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the SipDomain resource to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The Twilio-provided string that uniquely identifies the SipDomain resource to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^SD[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// A descriptive string that you created to describe the resource. It can be up to 64 characters long.
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// The HTTP method we should use to call <c>voice_fallback_url</c>. Can be: <c>GET</c> or <c>POST</c>.
    /// </summary>
    public VoiceFallbackMethod7? VoiceFallbackMethod { get; init; }

    /// <summary>
    /// The URL that we should call when an error occurs while retrieving or executing the TwiML requested by <c>voice_url</c>.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? VoiceFallbackUrl { get; init; }

    /// <summary>
    /// The HTTP method we should use to call <c>voice_url</c>
    /// </summary>
    public VoiceMethod15? VoiceMethod { get; init; }

    /// <summary>
    /// The HTTP method we should use to call <c>voice_status_callback_url</c>. Can be: <c>GET</c> or <c>POST</c>.
    /// </summary>
    public VoiceStatusCallbackMethod1? VoiceStatusCallbackMethod { get; init; }

    /// <summary>
    /// The URL that we should call to pass status parameters (such as call ended) to your application.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? VoiceStatusCallbackUrl { get; init; }

    /// <summary>
    /// The URL we should call when the domain receives a call.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? VoiceUrl { get; init; }

    /// <summary>
    /// Whether to allow SIP Endpoints to register with the domain to receive calls. Can be <c>true</c> or <c>false</c>. <c>true</c> allows SIP Endpoints to register with the domain to receive calls, <c>false</c> does not.
    /// </summary>
    public bool? SipRegistration { get; init; }

    /// <summary>
    /// The unique address you reserve on Twilio to which you route your SIP traffic. Domain names can contain letters, digits, and "-" and must end with <c>sip.twilio.com</c>.
    /// </summary>
    public string? DomainName { get; init; }

    /// <summary>
    /// Whether emergency calling is enabled for the domain. If enabled, allows emergency calls on the domain from phone numbers with validated addresses.
    /// </summary>
    public bool? EmergencyCallingEnabled { get; init; }

    /// <summary>
    /// Whether secure SIP is enabled for the domain. If enabled, TLS will be enforced and SRTP will be negotiated on all incoming calls to this sip domain.
    /// </summary>
    public bool? Secure { get; init; }

    /// <summary>
    /// The SID of the BYOC Trunk(Bring Your Own Carrier) resource that the Sip Domain will be associated with.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BY[0-9a-fA-F]{32}$")]
    public string? ByocTrunkSid { get; init; }

    /// <summary>
    /// Whether an emergency caller sid is configured for the domain. If present, this phone number will be used as the callback for the emergency call.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^PN[0-9a-fA-F]{32}$")]
    public string? EmergencyCallerSid { get; init; }
}
