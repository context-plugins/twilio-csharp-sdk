using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.Api20100401ValidationRequest;

/// <summary>
/// The inputs of the CreateValidationRequest operation.
/// </summary>
public sealed record CreateValidationRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> responsible for the new caller ID resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The phone number to verify in <see href="https://www.twilio.com/docs/glossary/what-e164">E.164</see> format, which consists of a + followed by the country code and subscriber number.
    /// </summary>
    public required string PhoneNumber { get; init; }

    /// <summary>
    /// A descriptive string that you create to describe the new caller ID resource. It can be up to 64 characters long. The default value is a formatted version of the phone number.
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// The number of seconds to delay before initiating the verification call. Can be an integer between <c>0</c> and <c>60</c>, inclusive. The default is <c>0</c>.
    /// </summary>
    public int? CallDelay { get; init; }

    /// <summary>
    /// The digits to dial after connecting the verification call.
    /// </summary>
    public string? Extension { get; init; }

    /// <summary>
    /// The URL we should call using the <c>status_callback_method</c> to send status information about the verification process to your application.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? StatusCallback { get; init; }

    /// <summary>
    /// The HTTP method we should use to call <c>status_callback</c>. Can be: <c>GET</c> or <c>POST</c>, and the default is <c>POST</c>.
    /// </summary>
    public StatusCallbackMethod15? StatusCallbackMethod { get; init; }
}
