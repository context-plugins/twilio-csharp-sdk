using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.MessagingV1UsAppToPerson;

/// <summary>
/// The inputs of the FetchUsAppToPerson operation.
/// </summary>
public sealed record FetchUsAppToPersonRequest
{
    /// <summary>
    /// The SID of the <see href="https://www.twilio.com/docs/messaging/api/service-resource">Messaging Service</see> to fetch the resource from.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^MG[0-9a-fA-F]{32}$")]
    public required string MessagingServiceSid { get; init; }

    /// <summary>
    /// The SID of the US A2P Compliance resource to fetch <c>QE2c6890da8086d771620e9b13fadeba0b</c>.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^QE[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }

    /// <summary>
    /// The version of the Messaging API to use for this request
    /// </summary>
    public string? XTwilioApiVersion { get; init; }
}
