using System.ComponentModel.DataAnnotations;
using TwilioSdk.Core.Validation;
using TwilioSdk.Core.Validation.Attributes;
using TwilioSdk.Models.Enums;

namespace TwilioSdk.Requests.Api20100401ShortCode;

/// <summary>
/// The inputs of the UpdateShortCode operation.
/// </summary>
public sealed record UpdateShortCodeRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that created the ShortCode resource(s) to update.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The Twilio-provided string that uniquely identifies the ShortCode resource to update
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^SC[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// A descriptive string that you created to describe this resource. It can be up to 64 characters long. By default, the <c>FriendlyName</c> is the short code.
    /// </summary>
    public string? FriendlyName { get; init; }

    /// <summary>
    /// The API version to use to start a new TwiML session. Can be: <c>2010-04-01</c> or <c>2008-08-01</c>.
    /// </summary>
    public string? ApiVersion { get; init; }

    /// <summary>
    /// The URL we should call when receiving an incoming SMS message to this short code.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? SmsUrl { get; init; }

    /// <summary>
    /// The HTTP method we should use when calling the <c>sms_url</c>. Can be: <c>GET</c> or <c>POST</c>.
    /// </summary>
    public SmsMethod14? SmsMethod { get; init; }

    /// <summary>
    /// The URL that we should call if an error occurs while retrieving or executing the TwiML from <c>sms_url</c>.
    /// </summary>
    [Format(FormatKind.Uri)]
    public string? SmsFallbackUrl { get; init; }

    /// <summary>
    /// The HTTP method that we should use to call the <c>sms_fallback_url</c>. Can be: <c>GET</c> or <c>POST</c>.
    /// </summary>
    public SmsFallbackMethod14? SmsFallbackMethod { get; init; }
}
