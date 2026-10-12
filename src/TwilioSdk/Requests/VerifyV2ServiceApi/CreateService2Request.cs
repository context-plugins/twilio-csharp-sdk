using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.VerifyV2ServiceApi;

/// <summary>
/// The inputs of the CreateService2 operation.
/// </summary>
public sealed record CreateService2Request
{
    /// <summary>
    /// A descriptive string that you create to describe the verification service. It can be up to 32 characters long. <b>This value should not contain PII.</b>
    /// </summary>
    public required string FriendlyName { get; init; }

    /// <summary>
    /// The length of the verification code to generate. Must be an integer value between 4 and 10, inclusive.
    /// </summary>
    public int? CodeLength { get; init; }

    /// <summary>
    /// Whether to perform a lookup with each verification started and return info about the phone number.
    /// </summary>
    public bool? LookupEnabled { get; init; }

    /// <summary>
    /// Whether to skip sending SMS verifications to landlines. Requires <c>lookup_enabled</c>.
    /// </summary>
    public bool? SkipSmsToLandlines { get; init; }

    /// <summary>
    /// Whether to ask the user to press a number before delivering the verify code in a phone call.
    /// </summary>
    public bool? DtmfInputRequired { get; init; }

    /// <summary>
    /// The name of an alternative text-to-speech service to use in phone calls. Applies only to TTS languages.
    /// </summary>
    public string? TtsName { get; init; }

    /// <summary>
    /// Whether to pass PSD2 transaction parameters when starting a verification.
    /// </summary>
    public bool? Psd2Enabled { get; init; }

    /// <summary>
    /// Whether to add a security warning at the end of an SMS verification body. Disabled by default and applies only to SMS. Example SMS body: <c>Your AppName verification code is: 1234. Don’t share this code with anyone; our employees will never ask for the code</c>
    /// </summary>
    public bool? DoNotShareWarningEnabled { get; init; }

    /// <summary>
    /// Whether to allow sending verifications with a custom code instead of a randomly generated one.
    /// </summary>
    public bool? CustomCodeEnabled { get; init; }

    /// <summary>
    /// Optional configuration for the Push factors. If true, include the date in the Challenge's response. Otherwise, the date is omitted from the response. See <see href="https://www.twilio.com/docs/verify/api/challenge">Challenge</see> resource’s details parameter for more info. Default: false. <b>Deprecated</b> do not use this parameter. This timestamp value is the same one as the one found in <c>date_created</c>, please use that one instead.
    /// </summary>
    public bool? PushIncludeDate { get; init; }

    /// <summary>
    /// Optional configuration for the Push factors. Set the APN Credential for this service. This will allow to send push notifications to iOS devices. See <see href="https://www.twilio.com/docs/notify/api/credential-resource">Credential Resource</see>
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CR[0-9a-fA-F]{32}$")]
    public string? PushApnCredentialSid { get; init; }

    /// <summary>
    /// Optional configuration for the Push factors. Set the FCM Credential for this service. This will allow to send push notifications to Android devices. See <see href="https://www.twilio.com/docs/notify/api/credential-resource">Credential Resource</see>
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^CR[0-9a-fA-F]{32}$")]
    public string? PushFcmCredentialSid { get; init; }

    /// <summary>
    /// Optional configuration for the TOTP factors. Set TOTP Issuer for this service. This will allow to configure the issuer of the TOTP URI. Defaults to the service friendly name if not provided.
    /// </summary>
    public string? TotpIssuer { get; init; }

    /// <summary>
    /// Optional configuration for the TOTP factors. Defines how often, in seconds, are TOTP codes generated. i.e, a new TOTP code is generated every time_step seconds. Must be between 20 and 60 seconds, inclusive. Defaults to 30 seconds
    /// </summary>
    public int? TotpTimeStep { get; init; }

    /// <summary>
    /// Optional configuration for the TOTP factors. Number of digits for generated TOTP codes. Must be between 3 and 8, inclusive. Defaults to 6
    /// </summary>
    public int? TotpCodeLength { get; init; }

    /// <summary>
    /// Optional configuration for the TOTP factors. The number of time-steps, past and future, that are valid for validation of TOTP codes. Must be between 0 and 2, inclusive. Defaults to 1
    /// </summary>
    public int? TotpSkew { get; init; }

    /// <summary>
    /// The default message <see href="https://www.twilio.com/docs/verify/api/templates">template</see>. Will be used for all SMS verifications unless explicitly overriden. SMS channel only.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^HJ[0-9a-fA-F]{32}$")]
    public string? DefaultTemplateSid { get; init; }

    /// <summary>
    /// The SID of the Messaging Service containing WhatsApp Sender(s) that Verify will use to send WhatsApp messages to your users.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^MG[0-9a-fA-F]{32}$")]
    public string? WhatsappMsgServiceSid { get; init; }

    /// <summary>
    /// The number to use as the WhatsApp Sender that Verify will use to send WhatsApp messages to your users.This WhatsApp Sender must be associated with a Messaging Service SID.
    /// </summary>
    public string? WhatsappFrom { get; init; }

    /// <summary>
    /// The Relying Party ID for Passkeys. This is the domain of your application, e.g. <c>example.com</c>. It is used to identify your application when creating Passkeys.
    /// </summary>
    public string? PasskeysRelyingPartyId { get; init; }

    /// <summary>
    /// The Relying Party Name for Passkeys. This is the name of your application, e.g. <c>Example App</c>. It is used to identify your application when creating Passkeys.
    /// </summary>
    public string? PasskeysRelyingPartyName { get; init; }

    /// <summary>
    /// The Relying Party Origins for Passkeys. This is the origin of your application, e.g. <c>login.example.com,www.example.com</c>. It is used to identify your application when creating Passkeys, it can have multiple origins split by <c>,</c>.
    /// </summary>
    public string? PasskeysRelyingPartyOrigins { get; init; }

    /// <summary>
    /// The Authenticator Attachment for Passkeys. This is the type of authenticator that will be used to create Passkeys. It can be empty or it can have the values <c>platform</c>, <c>cross-platform</c> or <c>any</c>.
    /// </summary>
    public string? PasskeysAuthenticatorAttachment { get; init; }

    /// <summary>
    /// Indicates whether credentials must be discoverable by the authenticator. It can be empty or it can have the values <c>required</c>, <c>preferred</c> or <c>discouraged</c>.
    /// </summary>
    public string? PasskeysDiscoverableCredentials { get; init; }

    /// <summary>
    /// The User Verification for Passkeys. This is the type of user verification that will be used to create Passkeys. It can be empty or it can have the values <c>required</c>, <c>preferred</c> or <c>discouraged</c>.
    /// </summary>
    public string? PasskeysUserVerification { get; init; }

    /// <summary>
    /// Whether to allow verifications from the service to reach the stream-events sinks if configured
    /// </summary>
    public bool? VerifyEventSubscriptionEnabled { get; init; }
}
