using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.VerifyV2RateLimit;

/// <summary>
/// The inputs of the CreateRateLimit operation.
/// </summary>
public sealed record CreateRateLimitRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/verify/api/service">Service</see> the resource is associated with.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^VA[0-9a-fA-F]{32}$")]
    public required string ServiceSid { get; init; }

    /// <summary>
    /// Provides a unique and addressable name to be assigned to this Rate Limit, assigned by the developer, to be optionally used in addition to SID. <b>This value should not contain PII.</b>
    /// </summary>
    public required string UniqueName { get; init; }

    /// <summary>
    /// Description of this Rate Limit
    /// </summary>
    public string? Description { get; init; }
}
