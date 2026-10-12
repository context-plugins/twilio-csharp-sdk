using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.VerifyV2Bucket;

/// <summary>
/// The inputs of the UpdateBucket operation.
/// </summary>
public sealed record UpdateBucketRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/verify/api/service">Service</see> the resource is associated with.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^VA[0-9a-fA-F]{32}$")]
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The Twilio-provided string that uniquely identifies the Rate Limit resource.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^RK[0-9a-fA-F]{32}$")]
    public required string RateLimitSid { get; init; }

    /// <summary>
    /// A 34 character string that uniquely identifies this Bucket.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^BL[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// Maximum number of requests permitted in during the interval.
    /// </summary>
    public int? Max { get; init; }

    /// <summary>
    /// Number of seconds that the rate limit will be enforced over.
    /// </summary>
    public int? Interval { get; init; }
}
