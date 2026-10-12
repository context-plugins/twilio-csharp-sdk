using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.Api20100401IncomingPhoneNumber;

/// <summary>
/// The inputs of the UpdateIncomingPhoneNumber operation.
/// </summary>
public sealed record UpdateIncomingPhoneNumberRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the IncomingPhoneNumber resource to update.  For more information, see <see href="https://www.twilio.com/docs/iam/api/subaccounts#exchanging-numbers">Exchanging Numbers Between Subaccounts</see>.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSidTemplate { get; init; }

    /// <summary>
    /// The Twilio-provided string that uniquely identifies the IncomingPhoneNumber resource to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^PN[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the IncomingPhoneNumber resource to update.  For more information, see <see href="https://www.twilio.com/docs/iam/api/subaccounts#exchanging-numbers">Exchanging Numbers Between Subaccounts</see>.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public string? AccountSid { get; init; }

    /// <summary>
    /// The API version to use for incoming calls made to the phone number. The default is <c>2010-04-01</c>.
    /// </summary>
    public string? ApiVersion { get; init; }

    /// <summary>
    /// A descriptive string that you created to describe this phone number. It can be up to 64 characters long. By default, this is a formatted version of the phone number.
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// The SID of the application that should handle SMS messages sent to the number. If an <c>sms_application_sid</c> is present, we ignore all of the <c>sms_*_url</c> urls and use those set on the application.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AP[0-9a-fA-F]{32}$")]
    public string? SmsApplicationSid { get; init; }

    /// <summary>
    /// The HTTP method that we should use to call <c>sms_fallback_url</c>. Can be: <c>GET</c> or <c>POST</c> and defaults to <c>POST</c>.
    /// </summary>
    public SmsFallbackMethod9? SmsFallbackMethod { get; init; }

    /// <summary>
    /// The URL that we should call when an error occurs while requesting or executing the TwiML defined by <c>sms_url</c>.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? SmsFallbackUrl { get; init; }

    /// <summary>
    /// The HTTP method that we should use to call <c>sms_url</c>. Can be: <c>GET</c> or <c>POST</c> and defaults to <c>POST</c>.
    /// </summary>
    public SmsMethod9? SmsMethod { get; init; }

    /// <summary>
    /// The URL we should call when the phone number receives an incoming SMS message.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? SmsUrl { get; init; }

    /// <summary>
    /// The URL we should call using the <c>status_callback_method</c> to send status information to your application.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? StatusCallback { get; init; }

    /// <summary>
    /// The HTTP method we should use to call <c>status_callback</c>. Can be: <c>GET</c> or <c>POST</c> and defaults to <c>POST</c>.
    /// </summary>
    public StatusCallbackMethod10? StatusCallbackMethod { get; init; }

    /// <summary>
    /// The SID of the application we should use to handle phone calls to the phone number. If a <c>voice_application_sid</c> is present, we ignore all of the voice urls and use only those set on the application. Setting a <c>voice_application_sid</c> will automatically delete your <c>trunk_sid</c> and vice versa.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AP[0-9a-fA-F]{32}$")]
    public string? VoiceApplicationSid { get; init; }

    /// <summary>
    /// Whether to lookup the caller's name from the CNAM database and post it to your app. Can be: <c>true</c> or <c>false</c> and defaults to <c>false</c>.
    /// </summary>
    public bool? VoiceCallerIdLookup { get; init; }

    /// <summary>
    /// The HTTP method that we should use to call <c>voice_fallback_url</c>. Can be: <c>GET</c> or <c>POST</c> and defaults to <c>POST</c>.
    /// </summary>
    public VoiceFallbackMethod9? VoiceFallbackMethod { get; init; }

    /// <summary>
    /// The URL that we should call when an error occurs retrieving or executing the TwiML requested by <c>url</c>.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? VoiceFallbackUrl { get; init; }

    /// <summary>
    /// The HTTP method that we should use to call <c>voice_url</c>. Can be: <c>GET</c> or <c>POST</c> and defaults to <c>POST</c>.
    /// </summary>
    public VoiceMethod9? VoiceMethod { get; init; }

    /// <summary>
    /// The URL that we should call to answer a call to the phone number. The <c>voice_url</c> will not be called if a <c>voice_application_sid</c> or a <c>trunk_sid</c> is set.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? VoiceUrl { get; init; }

    /// <summary>
    /// The parameter displays if emergency calling is enabled for this number. Active numbers may place emergency calls by dialing valid emergency numbers for the country.
    /// </summary>
    public IncomingPhoneNumberEnumEmergencyStatus? EmergencyStatus { get; init; }

    /// <summary>
    /// The SID of the emergency address configuration to use for emergency calling from this phone number.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AD[0-9a-fA-F]{32}$")]
    public string? EmergencyAddressSid { get; init; }

    /// <summary>
    /// The SID of the Trunk we should use to handle phone calls to the phone number. If a <c>trunk_sid</c> is present, we ignore all of the voice urls and voice applications and use only those set on the Trunk. Setting a <c>trunk_sid</c> will automatically delete your <c>voice_application_sid</c> and vice versa.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^TK[0-9a-fA-F]{32}$")]
    public string? TrunkSid { get; init; }

    public IncomingPhoneNumberEnumVoiceReceiveMode? VoiceReceiveMode { get; init; }

    /// <summary>
    /// The SID of the Identity resource that we should associate with the phone number. Some regions require an identity to meet local regulations.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^RI[0-9a-fA-F]{32}$")]
    public string? IdentitySid { get; init; }

    /// <summary>
    /// The SID of the Address resource we should associate with the phone number. Some regions require addresses to meet local regulations.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AD[0-9a-fA-F]{32}$")]
    public string? AddressSid { get; init; }

    /// <summary>
    /// The SID of the Bundle resource that you associate with the phone number. Some regions require a Bundle to meet local Regulations.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BU[0-9a-fA-F]{32}$")]
    public string? BundleSid { get; init; }
}
