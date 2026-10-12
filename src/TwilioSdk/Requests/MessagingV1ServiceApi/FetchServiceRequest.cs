using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.MessagingV1ServiceApi;

/// <summary>
/// The inputs of the FetchService operation.
/// </summary>
public sealed record FetchServiceRequest
{
    /// <summary>
    /// The SID of the Service resource to fetch.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^MG[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
