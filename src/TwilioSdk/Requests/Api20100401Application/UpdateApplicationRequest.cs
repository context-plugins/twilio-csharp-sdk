using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.Api20100401Application;

/// <summary>
/// The inputs of the UpdateApplication operation.
/// </summary>
public sealed record UpdateApplicationRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the Application resources to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The Twilio-provided string that uniquely identifies the Application resource to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AP[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// A descriptive string that you create to describe the resource. It can be up to 64 characters long.
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// The API version to use to start a new TwiML session. Can be: <c>2010-04-01</c> or <c>2008-08-01</c>. The default value is your account's default API version.
    /// </summary>
    public string? ApiVersion { get; init; }

    /// <summary>
    /// The URL we should call when the phone number assigned to this application receives a call.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? VoiceUrl { get; init; }

    /// <summary>
    /// The HTTP method we should use to call <c>voice_url</c>. Can be: <c>GET</c> or <c>POST</c>.
    /// </summary>
    public VoiceMethod7? VoiceMethod { get; init; }

    /// <summary>
    /// The URL that we should call when an error occurs retrieving or executing the TwiML requested by <c>url</c>.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? VoiceFallbackUrl { get; init; }

    /// <summary>
    /// The HTTP method we should use to call <c>voice_fallback_url</c>. Can be: <c>GET</c> or <c>POST</c>.
    /// </summary>
    public VoiceFallbackMethod7? VoiceFallbackMethod { get; init; }

    /// <summary>
    /// The URL we should call using the <c>status_callback_method</c> to send status information to your application.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? StatusCallback { get; init; }

    /// <summary>
    /// The HTTP method we should use to call <c>status_callback</c>. Can be: <c>GET</c> or <c>POST</c>.
    /// </summary>
    public StatusCallbackMethod6? StatusCallbackMethod { get; init; }

    /// <summary>
    /// Whether we should look up the caller's caller-ID name from the CNAM database (additional charges apply). Can be: <c>true</c> or <c>false</c>.
    /// </summary>
    public bool? VoiceCallerIdLookup { get; init; }

    /// <summary>
    /// The URL we should call when the phone number receives an incoming SMS message.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? SmsUrl { get; init; }

    /// <summary>
    /// The HTTP method we should use to call <c>sms_url</c>. Can be: <c>GET</c> or <c>POST</c>.
    /// </summary>
    public SmsMethod7? SmsMethod { get; init; }

    /// <summary>
    /// The URL that we should call when an error occurs while retrieving or executing the TwiML from <c>sms_url</c>.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? SmsFallbackUrl { get; init; }

    /// <summary>
    /// The HTTP method we should use to call <c>sms_fallback_url</c>. Can be: <c>GET</c> or <c>POST</c>.
    /// </summary>
    public SmsFallbackMethod7? SmsFallbackMethod { get; init; }

    /// <summary>
    /// Same as message_status_callback: The URL we should call using a POST method to send status information about SMS messages sent by the application. Deprecated, included for backwards compatibility.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? SmsStatusCallback { get; init; }

    /// <summary>
    /// The URL we should call using a POST method to send message status information to your application.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? MessageStatusCallback { get; init; }

    /// <summary>
    /// Whether to allow other Twilio accounts to dial this applicaton using Dial verb. Can be: <c>true</c> or <c>false</c>.
    /// </summary>
    public bool? PublicApplicationConnectEnabled { get; init; }
}
