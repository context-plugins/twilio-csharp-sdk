using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.VerifyV2VerificationCheck;

/// <summary>
/// The inputs of the CreateVerificationCheck operation.
/// </summary>
public sealed record CreateVerificationCheckRequest
{
    /// <summary>
    /// The SID of the verification <see href="https://www.twilio.com/docs/verify/api/service">Service</see> to create the resource under.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^VA[0-9a-fA-F]{32}$")]
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The 4-10 character string being verified.
    /// </summary>
    public string? Code { get; init; }

    /// <summary>
    /// The phone number or <see href="https://www.twilio.com/docs/verify/email">email</see> to verify. Either this parameter or the <c>verification_sid</c> must be specified. Phone numbers must be in <see href="https://www.twilio.com/docs/glossary/what-e164">E.164 format</see>.
    /// </summary>
    public string? To { get; init; }

    /// <summary>
    /// A SID that uniquely identifies the Verification Check. Either this parameter or the <c>to</c> phone number/<see href="https://www.twilio.com/docs/verify/email">email</see> must be specified.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^VE[0-9a-fA-F]{32}$")]
    public string? VerificationSid { get; init; }

    /// <summary>
    /// The amount of the associated PSD2 compliant transaction. Requires the PSD2 Service flag enabled.
    /// </summary>
    public string? Amount { get; init; }

    /// <summary>
    /// The payee of the associated PSD2 compliant transaction. Requires the PSD2 Service flag enabled.
    /// </summary>
    public string? Payee { get; init; }

    /// <summary>
    /// A sna client token received in sna url invocation response needs to be passed in Verification Check request and should match to get successful response.
    /// </summary>
    public string? SnaClientToken { get; init; }
}
