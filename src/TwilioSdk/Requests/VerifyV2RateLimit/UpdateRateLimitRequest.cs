using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.VerifyV2RateLimit;

/// <summary>
/// The inputs of the UpdateRateLimit operation.
/// </summary>
public sealed record UpdateRateLimitRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/verify/api/service">Service</see> the resource is associated with.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^VA[0-9a-fA-F]{32}$")]
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The Twilio-provided string that uniquely identifies the Rate Limit resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^RK[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// Description of this Rate Limit
    /// </summary>
    public string? Description { get; init; }
}
