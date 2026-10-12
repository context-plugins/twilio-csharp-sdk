using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.ProxyV1Session;

/// <summary>
/// The inputs of the FetchSession operation.
/// </summary>
public sealed record FetchSessionRequest
{
    /// <summary>
    /// The SID of the parent <see href="https://www.twilio.com/docs/proxy/api/service">Service</see> of the resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^KS[0-9a-fA-F]{32}$")]
    public required string ServiceSid { get; init; }

    /// <summary>
    /// The Twilio-provided string that uniquely identifies the Session resource to fetch.
    /// </summary>
    public required string Sid { get; init; }
}
