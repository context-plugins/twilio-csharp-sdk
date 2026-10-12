using System.ComponentModel.DataAnnotations;

namespace TwilioSdk.Requests.MessagingV1DomainConfigApi;

/// <summary>
/// The inputs of the FetchDomainConfig operation.
/// </summary>
public sealed record FetchDomainConfigRequest
{
    /// <summary>
    /// Unique string used to identify the domain that this config should be associated with.
    /// </summary>
    [StringLength(34, MinimumLength = 34)]
    [RegularExpression("^DN[0-9a-fA-F]{32}$")]
    public required string DomainSid { get; init; }
}
