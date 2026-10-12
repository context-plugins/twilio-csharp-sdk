using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.Api20100401Token;

/// <summary>
/// The inputs of the CreateToken operation.
/// </summary>
public sealed record CreateTokenRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/iam/api/account">Account</see> that will create the resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^AC[0-9a-fA-F]{32}$")]
    public required string AccountSid { get; init; }

    /// <summary>
    /// The duration in seconds for which the generated credentials are valid. The default value is 86400 (24 hours).
    /// </summary>
    public int? Ttl { get; init; }
}
