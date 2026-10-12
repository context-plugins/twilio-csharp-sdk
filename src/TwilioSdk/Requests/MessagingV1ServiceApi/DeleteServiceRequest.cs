using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.MessagingV1ServiceApi;

/// <summary>
/// The inputs of the DeleteService operation.
/// </summary>
public sealed record DeleteServiceRequest
{
    /// <summary>
    /// The SID of the Service resource to delete.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^MG[0-9a-fA-F]{32}$")]
    public required string Sid { get; init; }
}
