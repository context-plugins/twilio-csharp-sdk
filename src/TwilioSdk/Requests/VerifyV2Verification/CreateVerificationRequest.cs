using System.ComponentModel.DataAnnotations;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.VerifyV2Verification;

/// <summary>
/// The inputs of the CreateVerification operation.
/// </summary>
public sealed record CreateVerificationRequest
{
    /// <summary>
    /// The SID of the verification <see href="https://www.twilio.com/docs/verify/api/service">Service</see> to create the resource under.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^VA[0-9a-fA-F]{32}$")]
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The phone number or <see href="https://www.twilio.com/docs/verify/email">email</see> to verify. Phone numbers must be in <see href="https://www.twilio.com/docs/glossary/what-e164">E.164 format</see>.
    /// </summary>
    public required string To { get; init; }

    /// <summary>
    /// The verification method to use. One of: <see href="https://www.twilio.com/docs/verify/email"><c>email</c></see>, <c>sms</c>, <c>whatsapp</c>, <c>call</c>, <c>sna</c> or <c>auto</c>.
    /// </summary>
    public required string Channel { get; init; }

    /// <summary>
    /// A custom user defined friendly name that overwrites the existing one in the verification message
    /// </summary>
    public string? CustomFriendlyName { get; init; }

    /// <summary>
    /// The text of a custom message to use for the verification [DEPRECATED].
    /// </summary>
    public string? CustomMessage { get; init; }

    /// <summary>
    /// The digits to send after a phone call is answered, for example, to dial an extension. For more information, see the Programmable Voice documentation of <see href="https://www.twilio.com/docs/voice/twiml/number#attributes-sendDigits">sendDigits</see>.
    /// </summary>
    public string? SendDigits { get; init; }

    /// <summary>
    /// Locale will automatically resolve based on phone number country code for SMS, WhatsApp, and call channel verifications. It will fallback to English or the template’s default translation if the selected translation is not available. This parameter will override the automatic locale resolution. <see href="https://www.twilio.com/docs/verify/supported-languages">See supported languages and more information here</see>.
    /// </summary>
    public string? Locale { get; init; }

    /// <summary>
    /// A pre-generated code to use for verification. The code can be between 4 and 10 characters, inclusive.
    /// </summary>
    public string? CustomCode { get; init; }

    /// <summary>
    /// The amount of the associated PSD2 compliant transaction. Requires the PSD2 Service flag enabled.
    /// </summary>
    public string? Amount { get; init; }

    /// <summary>
    /// The payee of the associated PSD2 compliant transaction. Requires the PSD2 Service flag enabled.
    /// </summary>
    public string? Payee { get; init; }

    /// <summary>
    /// The custom key-value pairs of Programmable Rate Limits. Keys correspond to <c>unique_name</c> fields defined when <see href="https://www.twilio.com/docs/verify/api/service-rate-limits">creating your Rate Limit</see>. Associated value pairs represent values in the request that you are rate limiting on. You may include multiple Rate Limit values in each request.
    /// </summary>
    public object? RateLimits { get; init; }

    /// <summary>
    /// <see href="https://www.twilio.com/docs/verify/email"><c>email</c></see> channel configuration in json format. The fields 'from' and 'from_name' are optional but if included the 'from' field must have a valid email address.
    /// </summary>
    public object? ChannelConfiguration { get; init; }

    /// <summary>
    /// Your <see href="https://developers.google.com/identity/sms-retriever/verify#computing_your_apps_hash_string">App Hash</see> to be appended at the end of your verification SMS body. Applies only to SMS. Example SMS body: <c>&lt;#&gt; Your AppName verification code is: 1234 He42w354ol9</c>.
    /// </summary>
    public string? AppHash { get; init; }

    /// <summary>
    /// The message <see href="https://www.twilio.com/docs/verify/api/templates">template</see>. If provided, will override the default template for the Service. SMS and Voice channels only.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^HJ[0-9a-fA-F]{32}$")]
    public string? TemplateSid { get; init; }

    /// <summary>
    /// A stringified JSON object in which the keys are the template's special variables and the values are the variables substitutions.
    /// </summary>
    public string? TemplateCustomSubstitutions { get; init; }

    /// <summary>
    /// Strongly encouraged if using the auto channel. The IP address of the client's device. If provided, it has to be a valid IPv4 or IPv6 address.
    /// </summary>
    public string? DeviceIp { get; init; }

    /// <summary>
    /// An optional Boolean value to indicate the requirement of sna client token in the SNA URL invocation response for added security. This token must match in the Verification Check request to confirm phone number verification.
    /// </summary>
    public bool? EnableSnaClientToken { get; init; }

    /// <summary>
    /// Risk_check overrides Fraud Prevention measures like Fraud Guard, Geo Permissions etc per verification attempt basis, allowing Verify to block traffic considered fraudulent if enabled or bypass active protections if disabled. Can be: <c>enable</c>(default) or <c>disable</c>. For SMS channel only.
    /// </summary>
    public MessageEnumRiskCheck? RiskCheck { get; init; }

    /// <summary>
    /// A string containing a JSON map of key value pairs of tags to be recorded as metadata for the message. The tags will also be included as part of the verification and message status event type payloads. The object may contain up to 10 tags. Keys and values can each be up to 128 characters in length. <b>This value should not contain PII.</b>
    /// </summary>
    public string? Tags { get; init; }
}
